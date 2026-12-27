using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyApp.Core.Models;

namespace PharmacyManagement.Data
{
    public class SqlOrderRepository
    {
        public ValidationResult Checkout(int customerId, List<CartLine> cart, string tracking,
            int? savedAddressId, string house, string phone, string road, string district, string upazila, string location, string paymentMethod)
        {
            if(cart==null||cart.Count==0)return ValidationResult.Fail("Your cart is empty.");
            if (!new[] { "Cash on delivery (COD)", "Card", "bKash", "Nagad" }.Contains(paymentMethod))
                return ValidationResult.Fail("Choose a valid payment method.");
            using(var c=SqlConnectionFactory.Create())
            {
                c.Open(); using(var t=c.BeginTransaction(IsolationLevel.Serializable))
                try
                {
                    string customer;
                    using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText="SELECT FullName FROM dbo.Customers WHERE CustomerId=@id AND IsActive=1";q.Parameters.Add("@id",SqlDbType.Int).Value=customerId;customer=q.ExecuteScalar() as string;}
                    if(customer==null)return Fail(t,"Customer not found.");
                    int addressId;
                    if (savedAddressId.HasValue)
                    {
                        using (var q=c.CreateCommand()) { q.Transaction=t; q.CommandText="SELECT AddressId FROM dbo.CustomerAddresses WHERE AddressId=@address AND CustomerId=@customer"; q.Parameters.Add("@address",SqlDbType.Int).Value=savedAddressId.Value; q.Parameters.Add("@customer",SqlDbType.Int).Value=customerId; var v=q.ExecuteScalar(); if(v==null)return Fail(t,"Saved address was not found."); addressId=(int)v; }
                    }
                    else
                    {
                        using (var q=c.CreateCommand()) { q.Transaction=t; q.CommandText=@"INSERT dbo.CustomerAddresses(CustomerId,House,PhoneNumber,Road,District,UpazilaPourashava,LocationDetails) VALUES(@customer,@house,@phone,@road,@district,@upazila,@location); SELECT CAST(SCOPE_IDENTITY() AS int);"; q.Parameters.Add("@customer",SqlDbType.Int).Value=customerId; q.Parameters.Add("@house",SqlDbType.NVarChar,80).Value=house.Trim(); q.Parameters.Add("@phone",SqlDbType.NVarChar,25).Value=phone.Trim(); q.Parameters.Add("@road",SqlDbType.NVarChar,120).Value=road.Trim(); q.Parameters.Add("@district",SqlDbType.NVarChar,80).Value=district.Trim(); q.Parameters.Add("@upazila",SqlDbType.NVarChar,100).Value=upazila.Trim(); q.Parameters.Add("@location",SqlDbType.NVarChar,200).Value=location.Trim(); addressId=(int)q.ExecuteScalar(); }
                    }
                    decimal delivery=district.Trim().Equals("Dhaka",StringComparison.OrdinalIgnoreCase)?70m:120m;
                    bool rx=false;decimal total=0;
                    foreach(var line in cart)
                    using(var q=c.CreateCommand())
                    {
                        q.Transaction=t;q.CommandText=@"SELECT m.IsAntibiotic,m.SellingPrice,COALESCE(SUM(b.QuantityOnHand),0)
FROM dbo.Medicines m LEFT JOIN dbo.MedicineBatches b ON b.MedicineId=m.MedicineId AND b.ExpiryDate>=CAST(GETDATE() AS date)
WHERE m.MedicineId=@id AND m.IsActive=1 GROUP BY m.IsAntibiotic,m.SellingPrice";
                        q.Parameters.Add("@id",SqlDbType.Int).Value=line.MedicineId;
                        using(var r=q.ExecuteReader()){if(!r.Read())return Fail(t,"Medicine not found.");rx|=r.GetBoolean(0);total+=r.GetDecimal(1)*line.Quantity;if(r.GetInt32(2)<line.Quantity)return Fail(t,"Insufficient stock.");}
                    }
                    int? rxId=null;
                    if(rx){using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText="SELECT PrescriptionId FROM dbo.Prescriptions WHERE TrackingNumber=@x AND CustomerId=@c AND Status IN ('Submitted','Reviewed') AND (ExpiresAt IS NULL OR ExpiresAt>=CAST(GETDATE() AS date))";q.Parameters.Add("@x",SqlDbType.NVarChar,30).Value=(tracking??"").Trim();q.Parameters.Add("@c",SqlDbType.Int).Value=customerId;var v=q.ExecuteScalar();if(v==null)return Fail(t,"Valid prescription tracking number not found.");rxId=Convert.ToInt32(v);}}
                    total += delivery + (paymentMethod == "COD" ? 10m : 0m);
                    int sale;
                    using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText="INSERT dbo.Sales(CustomerId,AddressId,DeliveryCharge,PaymentMethod,TotalAmount,Status,TrackingNumber) VALUES(@c,@address,@delivery,@method,@total,@status,@rx);SELECT CAST(SCOPE_IDENTITY() AS int)";q.Parameters.Add("@c",SqlDbType.Int).Value=customerId;q.Parameters.Add("@address",SqlDbType.Int).Value=addressId;q.Parameters.Add("@delivery",SqlDbType.Decimal).Value=delivery;q.Parameters.Add("@method",SqlDbType.NVarChar,30).Value=paymentMethod;q.Parameters.Add("@total",SqlDbType.Decimal).Value=total;q.Parameters["@total"].Precision=12;q.Parameters["@total"].Scale=2;q.Parameters.Add("@status",SqlDbType.NVarChar,20).Value=rx?"Pending":"Paid";q.Parameters.Add("@rx",SqlDbType.NVarChar,30).Value=rx?(object)tracking.Trim():DBNull.Value;sale=(int)q.ExecuteScalar();}
                    foreach(var line in cart)
                    {
                        int batch;
                        using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText="SELECT TOP 1 BatchId FROM dbo.MedicineBatches WHERE MedicineId=@m AND QuantityOnHand>=@qty AND ExpiryDate>=CAST(GETDATE() AS date) ORDER BY ExpiryDate";q.Parameters.Add("@m",SqlDbType.Int).Value=line.MedicineId;q.Parameters.Add("@qty",SqlDbType.Int).Value=line.Quantity;var v=q.ExecuteScalar();if(v==null)return Fail(t,"No single unexpired batch has enough stock.");batch=(int)v;}
                        using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText=@"INSERT dbo.SaleItems(SaleId,MedicineId,BatchId,PrescriptionItemId,Quantity,UnitPriceAtSale)
SELECT @sale,m.MedicineId,@batch,pi.PrescriptionItemId,@qty,m.SellingPrice FROM dbo.Medicines m
OUTER APPLY(SELECT TOP 1 PrescriptionItemId FROM dbo.PrescriptionItems WHERE PrescriptionId=@rx AND MedicineId=m.MedicineId)pi
WHERE m.MedicineId=@m";
                        q.Parameters.Add("@sale",SqlDbType.Int).Value=sale;q.Parameters.Add("@batch",SqlDbType.Int).Value=batch;q.Parameters.Add("@qty",SqlDbType.Int).Value=line.Quantity;q.Parameters.Add("@rx",SqlDbType.Int).Value=(object)rxId??DBNull.Value;q.Parameters.Add("@m",SqlDbType.Int).Value=line.MedicineId;q.ExecuteNonQuery();}
                        if(!rx)using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText="UPDATE dbo.MedicineBatches SET QuantityOnHand=QuantityOnHand-@qty WHERE BatchId=@b";q.Parameters.Add("@qty",SqlDbType.Int).Value=line.Quantity;q.Parameters.Add("@b",SqlDbType.Int).Value=batch;q.ExecuteNonQuery();}
                    }
                    if(!rx)using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText="INSERT dbo.Payments(SaleId,Method,Amount,Status,ProcessedAt) VALUES(@s,@method,@a,N'Successful',SYSUTCDATETIME())";q.Parameters.Add("@s",SqlDbType.Int).Value=sale;q.Parameters.Add("@method",SqlDbType.NVarChar,30).Value=paymentMethod;q.Parameters.Add("@a",SqlDbType.Decimal).Value=total;q.ExecuteNonQuery();}
                    t.Commit();return ValidationResult.Ok(rx?"Prescription request submitted.":"Order completed.");
                }catch{t.Rollback();throw;}
            }
        }
        public List<Order> GetPendingRequests()=>Load("s.Status='Pending'",null);
        public List<Order> GetOrdersByCustomer(int id)=>Load("s.CustomerId=@id",id);
        private List<Order> Load(string where,int? id)
        {
            var list=new List<Order>();using(var c=SqlConnectionFactory.Create()){c.Open();using(var q=c.CreateCommand()){q.CommandText="SELECT s.SaleId,s.CustomerId,c.FullName,s.TrackingNumber,s.Status,s.RejectReason,s.CreatedAt,s.ProcessedAt FROM dbo.Sales s LEFT JOIN dbo.Customers c ON c.CustomerId=s.CustomerId WHERE "+where+" ORDER BY s.CreatedAt DESC";if(id.HasValue)q.Parameters.Add("@id",SqlDbType.Int).Value=id.Value;using(var r=q.ExecuteReader())while(r.Read())list.Add(new Order{OrderId=r.GetInt32(0),CustomerId=r.IsDBNull(1)?(int?)null:r.GetInt32(1),CustomerName=r.IsDBNull(2)?"Walk-in":r.GetString(2),TrackingNumber=r.IsDBNull(3)?null:r.GetString(3),Status=r.GetString(4)=="Pending"?OrderStatus.Pending:r.GetString(4)=="Rejected"?OrderStatus.Rejected:r.GetString(4)=="Cancelled"?OrderStatus.Cancelled:OrderStatus.Completed,RejectReason=r.IsDBNull(5)?null:r.GetString(5),CreatedAt=r.GetDateTime(6),ProcessedAt=r.IsDBNull(7)?(DateTime?)null:r.GetDateTime(7)});}foreach(var o in list)using(var q=c.CreateCommand()){q.CommandText="SELECT si.MedicineId,m.Name,si.Quantity,si.UnitPriceAtSale FROM dbo.SaleItems si JOIN dbo.Medicines m ON m.MedicineId=si.MedicineId WHERE si.SaleId=@s";q.Parameters.Add("@s",SqlDbType.Int).Value=o.OrderId;using(var r=q.ExecuteReader())while(r.Read())o.Items.Add(new OrderItem{MedicineId=r.GetInt32(0),MedicineName=r.GetString(1),Quantity=r.GetInt32(2),UnitPrice=r.GetDecimal(3)});}}return list;
        }
        public ValidationResult Approve(int id,int pharmacist){return Decide(id,pharmacist,null);}
        public ValidationResult Reject(int id,int pharmacist,string reason){if(string.IsNullOrWhiteSpace(reason))return ValidationResult.Fail("A reason is required.");return Decide(id,pharmacist,reason.Trim());}
        private ValidationResult Decide(int id,int pharmacist,string reason)
        {
            using(var c=SqlConnectionFactory.Create()){c.Open();using(var t=c.BeginTransaction()){try{using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText="SELECT PharmacistId FROM dbo.Pharmacists WHERE PharmacistId=@p AND IsActive=1";q.Parameters.Add("@p",SqlDbType.Int).Value=pharmacist;if(q.ExecuteScalar()==null)return Fail(t,"Pharmacist not found.");}
                using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText=reason==null?"UPDATE dbo.Sales SET Status='Paid',ProcessedAt=SYSUTCDATETIME() WHERE SaleId=@id AND Status='Pending'":"UPDATE dbo.Sales SET Status='Rejected',RejectReason=@r,ProcessedAt=SYSUTCDATETIME() WHERE SaleId=@id AND Status='Pending'";q.Parameters.Add("@id",SqlDbType.Int).Value=id;if(reason!=null)q.Parameters.Add("@r",SqlDbType.NVarChar,500).Value=reason;if(q.ExecuteNonQuery()!=1)return Fail(t,"Pending request not found.");}
                if(reason==null){using(var q=c.CreateCommand()){q.Transaction=t;q.CommandText="UPDATE b SET b.QuantityOnHand=b.QuantityOnHand-si.Quantity FROM dbo.MedicineBatches b JOIN dbo.SaleItems si ON si.BatchId=b.BatchId WHERE si.SaleId=@id; INSERT dbo.Payments(SaleId,Method,Amount,Status,ProcessedAt) SELECT SaleId,N'Simulated',TotalAmount,N'Successful',SYSUTCDATETIME() FROM dbo.Sales WHERE SaleId=@id";q.Parameters.Add("@id",SqlDbType.Int).Value=id;q.ExecuteNonQuery();}}
                t.Commit();return ValidationResult.Ok(reason==null?"Request approved.":"Request rejected.");
            }catch{t.Rollback();throw;}}}
        }
        public ValidationResult Cancel(int id){using(var c=SqlConnectionFactory.Create())using(var q=c.CreateCommand()){q.CommandText="UPDATE dbo.Sales SET Status='Cancelled',ProcessedAt=SYSUTCDATETIME() WHERE SaleId=@id AND Status='Pending'";q.Parameters.Add("@id",SqlDbType.Int).Value=id;c.Open();return q.ExecuteNonQuery()==1?ValidationResult.Ok("Request cancelled."):ValidationResult.Fail("Only pending requests can be cancelled.");}}
        private static ValidationResult Fail(SqlTransaction t,string message){t.Rollback();return ValidationResult.Fail(message);}
    }
}
