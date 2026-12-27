using System;
using System.Collections.Generic;
using System.Linq;
using PharmacyApp.Core.Models;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Data;

namespace PharmacyApp.Core.Services
{
    public class AuthService
    {
        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || password == null) return null;
            byte[] hash;
            using (var sha = SHA256.Create()) hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            string name = username.Trim();
            foreach (var account in new[] {
                new { Table = "Customers", Id = "CustomerId", Role = Role.Customer },
                new { Table = "Pharmacists", Id = "PharmacistId", Role = Role.Pharmacist },
                new { Table = "Admin", Id = "AdminId", Role = Role.Admin }
            })
            {
                using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT " + account.Id + ", FullName FROM dbo." + account.Table +
                        " WHERE Username=@login AND PasswordHash=@hash" +
                        (account.Table == "Admin" ? "" : " AND IsActive=1");
                    command.Parameters.Add("@login", SqlDbType.NVarChar, 254).Value = name;
                    command.Parameters.Add("@hash", SqlDbType.VarBinary, 256).Value = hash;
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                        if (reader.Read()) return new User {
                            UserId = Convert.ToInt32(reader.GetValue(0)), Username = name,
                            FullName = reader.GetString(1), Role = account.Role, IsActive = true
                        };
                }
            }
            return null;
        }

        public ValidationResult RegisterCustomer(string username, string password, string fullName)
        {
            string loginName = (username ?? "").Trim();
            if (loginName.Length == 0 || string.IsNullOrWhiteSpace(fullName))
                return ValidationResult.Fail("Username and full name are required.");
            if (loginName.Length > 254 || fullName.Trim().Length > 120)
                return ValidationResult.Fail("Username or full name is too long.");
            if (string.IsNullOrEmpty(password) || password.Length < 6)
                return ValidationResult.Fail("Password needs at least 6 characters.");
            byte[] hash;
            using (var sha = SHA256.Create()) hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            try
            {
                using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"INSERT dbo.Customers(FullName,Username,PasswordHash)
VALUES(@name,@username,@hash);";
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = fullName.Trim();
                    command.Parameters.Add("@username", SqlDbType.NVarChar, 254).Value = loginName;
                    command.Parameters.Add("@hash", SqlDbType.VarBinary, 256).Value = hash;
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                return ValidationResult.Ok("Account created. You can sign in now.");
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return ValidationResult.Fail("That username is already taken.");
            }
        }
    }

    public class InventoryService
    {
        public List<Medicine> GetAll()
        {
            var result = new List<Medicine>();
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT m.MedicineId, m.Name, m.Strength, m.DosageForm, m.IsAntibiotic,
       m.SellingPrice, m.IsActive,
       COALESCE(SUM(CASE WHEN b.ExpiryDate >= CAST(GETDATE() AS date)
                         THEN b.QuantityOnHand ELSE 0 END), 0) AS StockQuantity,
       MIN(CASE WHEN b.QuantityOnHand > 0 AND b.ExpiryDate >= CAST(GETDATE() AS date)
                THEN b.ExpiryDate END) AS ExpiryDate
FROM dbo.Medicines m
LEFT JOIN dbo.MedicineBatches b ON b.MedicineId = m.MedicineId
WHERE m.IsActive = 1
GROUP BY m.MedicineId, m.Name, m.Strength, m.DosageForm,
         m.IsAntibiotic, m.SellingPrice, m.IsActive
ORDER BY m.Name;";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new Medicine {
                            MedicineId = reader.GetInt32(0), Name = reader.GetString(1),
                            GenericName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Category = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            IsAntibiotic = reader.GetBoolean(4), UnitPrice = reader.GetDecimal(5),
                            IsActive = reader.GetBoolean(6), StockQuantity = Convert.ToInt32(reader.GetValue(7)),
                            ReorderLevel = 10,
                            ExpiryDate = reader.IsDBNull(8) ? DateTime.MaxValue : reader.GetDateTime(8)
                        });
                    }
                }
            }
            return result;
        }

        public List<Medicine> GetLowStock()
        {
            return GetAll().Where(m => m.IsLowStock).ToList();
        }

        public List<Medicine> GetOutOfStock()
        {
            return GetAll().Where(m => !m.IsInStock).ToList();
        }

        public ValidationResult AddMedicine(Medicine medicine)
        {
            string error = Check(medicine);
            if (error != null) return ValidationResult.Fail(error);
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int medicineId;
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = @"INSERT dbo.Medicines
(Name, Strength, DosageForm, SellingPrice, IsAntibiotic, IsPrescriptionRequired, IsActive)
VALUES (@name, @strength, @form, @price, @antibiotic, @antibiotic, 1);
SELECT CAST(SCOPE_IDENTITY() AS int);";
                            command.Parameters.AddWithValue("@name", medicine.Name.Trim());
                            command.Parameters.AddWithValue("@strength", (object)(medicine.GenericName ?? "") ?? DBNull.Value);
                            command.Parameters.AddWithValue("@form", (object)(medicine.Category ?? "Other"));
                            command.Parameters.AddWithValue("@price", medicine.UnitPrice);
                            command.Parameters.AddWithValue("@antibiotic", medicine.IsAntibiotic);
                            medicineId = (int)command.ExecuteScalar();
                        }
                        if (medicine.StockQuantity > 0)
                        {
                            using (var command = connection.CreateCommand())
                            {
                                command.Transaction = transaction;
                                command.CommandText = @"INSERT dbo.MedicineBatches
(MedicineId, BatchNumber, QuantityReceived, QuantityOnHand, ExpiryDate)
VALUES (@id, @batch, @qty, @qty, @expiry);";
                                command.Parameters.AddWithValue("@id", medicineId);
                                command.Parameters.AddWithValue("@batch", "OPEN-" + Guid.NewGuid().ToString("N").Substring(0, 12));
                                command.Parameters.AddWithValue("@qty", medicine.StockQuantity);
                                command.Parameters.AddWithValue("@expiry", medicine.ExpiryDate.Date);
                                command.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        return ValidationResult.Ok("Medicine added to database.");
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public ValidationResult UpdateMedicine(Medicine medicine)
        {
            string error = Check(medicine);
            if (error != null) return ValidationResult.Fail(error);
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"UPDATE dbo.Medicines SET Name=@name, Strength=@strength,
DosageForm=@form, SellingPrice=@price, IsAntibiotic=@antibiotic, IsPrescriptionRequired=@antibiotic
WHERE MedicineId=@id AND IsActive=1;";
                command.Parameters.AddWithValue("@name", medicine.Name.Trim());
                command.Parameters.AddWithValue("@strength", medicine.GenericName ?? "");
                command.Parameters.AddWithValue("@form", medicine.Category ?? "Other");
                command.Parameters.AddWithValue("@price", medicine.UnitPrice);
                command.Parameters.AddWithValue("@antibiotic", medicine.IsAntibiotic);
                command.Parameters.AddWithValue("@id", medicine.MedicineId);
                connection.Open();
                return command.ExecuteNonQuery() == 1
                    ? ValidationResult.Ok("Medicine updated in database.")
                    : ValidationResult.Fail("Medicine not found.");
            }
        }

        public ValidationResult Restock(int id, int qty)
        {
            if (qty <= 0) return ValidationResult.Fail("Quantity must be more than zero.");
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"DECLARE @batch int;
SELECT TOP (1) @batch=BatchId FROM dbo.MedicineBatches
WHERE MedicineId=@id AND ExpiryDate >= CAST(GETDATE() AS date)
ORDER BY ExpiryDate;
IF @batch IS NULL
    INSERT dbo.MedicineBatches (MedicineId,BatchNumber,QuantityReceived,QuantityOnHand,ExpiryDate)
    SELECT MedicineId, CONCAT('RESTOCK-',CONVERT(varchar(36),NEWID())),@qty,@qty,DATEADD(year,2,CAST(GETDATE() AS date))
    FROM dbo.Medicines WHERE MedicineId=@id AND IsActive=1;
ELSE
    UPDATE dbo.MedicineBatches SET QuantityReceived=QuantityReceived+@qty,
           QuantityOnHand=QuantityOnHand+@qty WHERE BatchId=@batch;
SELECT @@ROWCOUNT;";
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@qty", qty);
                connection.Open();
                int changed = Convert.ToInt32(command.ExecuteScalar());
                return changed > 0 ? ValidationResult.Ok("Stock updated in database.")
                    : ValidationResult.Fail("Medicine not found.");
            }
        }

        private static string Check(Medicine medicine)
        {
            if (medicine == null || string.IsNullOrWhiteSpace(medicine.Name))
                return "Medicine name is required.";
            if (medicine.StockQuantity < 0 || medicine.ReorderLevel < 0 || medicine.UnitPrice < 0)
                return "Numbers cannot be negative.";
            return null;
        }
    }

    public class PrescriptionService
    {
        public PrescriptionView Track(string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber)) return null;
            PrescriptionView view = null;
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT p.PrescriptionId, c.FullName, p.TrackingNumber,
COALESCE(p.ExpiresAt, DATEADD(year,1,CAST(p.SubmittedAt AS date))) AS ExpiresAt, p.Status
FROM dbo.Prescriptions p JOIN dbo.Customers c ON c.CustomerId=p.CustomerId
WHERE p.TrackingNumber=@tracking;";
                    command.Parameters.Add("@tracking", SqlDbType.NVarChar, 30).Value = trackingNumber.Trim();
                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        view = new PrescriptionView {
                            TrackingNumber = reader.GetString(2), PatientName = reader.GetString(1),
                            ExpiryDate = reader.GetDateTime(3),
                            Status = reader.GetString(4) == "Rejected" ? PrescriptionStatus.Expired : PrescriptionStatus.Active
                        };
                        int id = reader.GetInt32(0);
                    }
                }
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT COALESCE(m.Name,pi.RequestedName), pi.RequestedQuantity,
COALESCE(pi.DispensedQuantity,0), pi.Decision
FROM dbo.PrescriptionItems pi LEFT JOIN dbo.Medicines m ON m.MedicineId=pi.MedicineId
JOIN dbo.Prescriptions p ON p.PrescriptionId=pi.PrescriptionId
WHERE p.TrackingNumber=@tracking ORDER BY pi.PrescriptionItemId;";
                    command.Parameters.Add("@tracking", SqlDbType.NVarChar, 30).Value = trackingNumber.Trim();
                    using (var reader = command.ExecuteReader())
                        while (reader.Read())
                        {
                            int prescribed = reader.GetInt32(1);
                            int dispensed = reader.GetInt32(2);
                            view.Lines.Add(new PrescriptionLine {
                                MedicineName = reader.GetString(0), PrescribedQty = prescribed,
                                DispensedQty = dispensed, RemainingQty = Math.Max(0, prescribed-dispensed)
                            });
                        }
                }
            }
            if (view.ExpiryDate.Date < DateTime.Today) view.Status = PrescriptionStatus.Expired;
            else if (view.Lines.Count > 0 && view.Lines.All(x => x.RemainingQty == 0)) view.Status = PrescriptionStatus.Completed;
            else if (view.Lines.Any(x => x.DispensedQty > 0)) view.Status = PrescriptionStatus.PartiallyFilled;
            else view.Status = PrescriptionStatus.Active;
            return view;
        }
    }

    public class OrderService
    {
        public ValidationResult Checkout(int customerId, List<CartLine> cart, string trackingNumber,
            int? savedAddressId, string house, string phone, string road, string district, string upazilaPourashava, string locationDetails, string paymentMethod, decimal deliveryCharge)
        {
            return new PharmacyManagement.Data.SqlOrderRepository().Checkout(customerId, cart, trackingNumber,
                savedAddressId, house, phone, road, district, upazilaPourashava, locationDetails, paymentMethod, deliveryCharge);
        }

        public List<Order> GetPendingRequests()
        {
            return new PharmacyManagement.Data.SqlOrderRepository().GetPendingRequests();
        }

        public ValidationResult Approve(int orderId, int pharmacistId)
        {
            return new PharmacyManagement.Data.SqlOrderRepository().Approve(orderId, pharmacistId);
        }

        public ValidationResult Reject(int orderId, int pharmacistId, string reason)
        {
            return new PharmacyManagement.Data.SqlOrderRepository().Reject(orderId, pharmacistId, reason);
        }

        public List<Order> GetOrdersByCustomer(int customerId)
        {
            return new PharmacyManagement.Data.SqlOrderRepository().GetOrdersByCustomer(customerId);
        }

        public ValidationResult Cancel(int orderId)
        {
            return new PharmacyManagement.Data.SqlOrderRepository().Cancel(orderId);
        }

        public List<Order> GetSalesHistory(DateTime from, DateTime to)
        {
            var result = new List<Order>();
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"SELECT s.SaleId,s.CustomerId,COALESCE(c.FullName,N'Walk-in customer'),
s.CreatedAt,s.TotalAmount,s.Status
FROM dbo.Sales s LEFT JOIN dbo.Customers c ON c.CustomerId=s.CustomerId
WHERE s.CreatedAt>=@from AND s.CreatedAt<@to AND s.Status IN ('Paid','Fulfilled')
ORDER BY s.CreatedAt DESC;";
                    command.Parameters.Add("@from",SqlDbType.DateTime2).Value=from.Date;
                    command.Parameters.Add("@to",SqlDbType.DateTime2).Value=to.Date.AddDays(1);
                    using (var reader=command.ExecuteReader())
                        while(reader.Read())
                            result.Add(new Order {
                                OrderId=reader.GetInt32(0),
                                CustomerId=reader.IsDBNull(1)?(int?)null:reader.GetInt32(1),
                                CustomerName=reader.GetString(2),CreatedAt=reader.GetDateTime(3),
                                ProcessedAt=reader.GetDateTime(3),Status=OrderStatus.Completed
                            });
                }
                foreach(var order in result)
                {
                    using(var command=connection.CreateCommand())
                    {
                        command.CommandText=@"SELECT si.MedicineId,m.Name,si.Quantity,si.UnitPriceAtSale,
p.TrackingNumber
FROM dbo.SaleItems si JOIN dbo.Medicines m ON m.MedicineId=si.MedicineId
LEFT JOIN dbo.PrescriptionItems pi ON pi.PrescriptionItemId=si.PrescriptionItemId
LEFT JOIN dbo.Prescriptions p ON p.PrescriptionId=pi.PrescriptionId
WHERE si.SaleId=@id ORDER BY si.SaleItemId;";
                        command.Parameters.Add("@id",SqlDbType.Int).Value=order.OrderId;
                        using(var reader=command.ExecuteReader())
                            while(reader.Read())
                            {
                                order.Items.Add(new OrderItem {
                                    MedicineId=reader.GetInt32(0),MedicineName=reader.GetString(1),
                                    Quantity=reader.GetInt32(2),UnitPrice=reader.GetDecimal(3)
                                });
                                if(!reader.IsDBNull(4)) order.TrackingNumber=reader.GetString(4);
                            }
                    }
                }
            }
            return result;
        }

    }
}
