using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyApp.Core.Models;

namespace PharmacyManagement.Data
{
    public class SqlCounterSaleRepository
    {
        public ValidationResult Complete(List<CartLine> cart)
        {
            if (cart == null || cart.Count == 0) return ValidationResult.Fail("Add at least one medicine.");
            using (var connection = SqlConnectionFactory.Create())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        decimal total = 0;
                        var selected = new List<Tuple<int, int, decimal>>();
                        foreach (var line in cart)
                        {
                            using (var command = connection.CreateCommand())
                            {
                                command.Transaction = transaction;
                                command.CommandText = @"SELECT m.SellingPrice,
 COALESCE(SUM(CASE WHEN b.ExpiryDate >= CAST(GETDATE() AS date) THEN b.QuantityOnHand ELSE 0 END),0),
 m.IsAntibiotic
 FROM dbo.Medicines m WITH (UPDLOCK,HOLDLOCK)
 LEFT JOIN dbo.MedicineBatches b ON b.MedicineId=m.MedicineId
 WHERE m.MedicineId=@id AND m.IsActive=1
 GROUP BY m.SellingPrice,m.IsAntibiotic;";
                                command.Parameters.Add("@id", SqlDbType.Int).Value = line.MedicineId;
                                using (var reader = command.ExecuteReader())
                                {
                                    if (!reader.Read()) return Rollback(transaction, "Medicine not found.");
                                    decimal price = reader.GetDecimal(0);
                                    int available = reader.GetInt32(1);
                                    bool rx = reader.GetBoolean(2);
                                    if (rx) return Rollback(transaction, "Prescription sales need the prescription-review connection.");
                                    if (available < line.Quantity) return Rollback(transaction, "Not enough unexpired stock.");
                                    total += price * line.Quantity;
                                    selected.Add(Tuple.Create(line.MedicineId, line.Quantity, price));
                                }
                            }
                        }

                        int saleId;
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = @"INSERT dbo.Sales(CustomerId,TotalAmount,Status)
VALUES(NULLIF(@customer,0),@total,'Paid'); SELECT CAST(SCOPE_IDENTITY() AS int);";
                            command.Parameters.Add("@customer", SqlDbType.Int).Value = DBNull.Value;
                            command.Parameters.Add("@total", SqlDbType.Decimal).Value = total;
                            command.Parameters["@total"].Precision = 12;
                            command.Parameters["@total"].Scale = 2;
                            saleId = (int)command.ExecuteScalar();
                        }

                        foreach (var line in selected)
                        {
                            int remaining = line.Item2;
                            using (var command = connection.CreateCommand())
                            {
                                command.Transaction = transaction;
                                command.CommandText = @"SELECT BatchId,QuantityOnHand FROM dbo.MedicineBatches WITH (UPDLOCK,HOLDLOCK)
WHERE MedicineId=@id AND QuantityOnHand>0 AND ExpiryDate>=CAST(GETDATE() AS date)
ORDER BY ExpiryDate,BatchId;";
                                command.Parameters.Add("@id", SqlDbType.Int).Value = line.Item1;
                                var batches = new List<Tuple<int,int>>();
                                using (var reader = command.ExecuteReader())
                                    while (reader.Read()) batches.Add(Tuple.Create(reader.GetInt32(0),reader.GetInt32(1)));
                                foreach (var batch in batches)
                                {
                                    if (remaining == 0) break;
                                    int take = Math.Min(remaining,batch.Item2);
                                    using (var update = connection.CreateCommand())
                                    {
                                        update.Transaction = transaction;
                                        update.CommandText = "UPDATE dbo.MedicineBatches SET QuantityOnHand=QuantityOnHand-@qty WHERE BatchId=@batch;";
                                        update.Parameters.Add("@qty",SqlDbType.Int).Value=take;
                                        update.Parameters.Add("@batch",SqlDbType.Int).Value=batch.Item1;
                                        update.ExecuteNonQuery();
                                    }
                                    using (var insert = connection.CreateCommand())
                                    {
                                        insert.Transaction=transaction;
                                        insert.CommandText=@"INSERT dbo.SaleItems(SaleId,MedicineId,BatchId,Quantity,UnitPriceAtSale)
VALUES(@sale,@medicine,@batch,@qty,@price);";
                                        insert.Parameters.Add("@sale",SqlDbType.Int).Value=saleId;
                                        insert.Parameters.Add("@medicine",SqlDbType.Int).Value=line.Item1;
                                        insert.Parameters.Add("@batch",SqlDbType.Int).Value=batch.Item1;
                                        insert.Parameters.Add("@qty",SqlDbType.Int).Value=take;
                                        insert.Parameters.Add("@price",SqlDbType.Decimal).Value=line.Item3;
                                        insert.Parameters["@price"].Precision=10; insert.Parameters["@price"].Scale=2;
                                        insert.ExecuteNonQuery();
                                    }
                                    remaining -= take;
                                }
                                if (remaining > 0) return Rollback(transaction,"Stock changed. Please retry the sale.");
                            }
                        }
                        using (var command=connection.CreateCommand())
                        {
                            command.Transaction=transaction;
                            command.CommandText="INSERT dbo.Payments(SaleId,Method,Amount,Status,ProcessedAt) VALUES(@sale,N'Cash',@amount,N'Successful',SYSUTCDATETIME());";
                            command.Parameters.Add("@sale",SqlDbType.Int).Value=saleId;
                            command.Parameters.Add("@amount",SqlDbType.Decimal).Value=total;
                            command.Parameters["@amount"].Precision=12; command.Parameters["@amount"].Scale=2;
                            command.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        return ValidationResult.Ok("Sale #" + saleId + " completed. Total " + total.ToString("N2") + ".");
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static ValidationResult Rollback(SqlTransaction transaction,string message)
        {
            transaction.Rollback();
            return ValidationResult.Fail(message);
        }
    }
}
