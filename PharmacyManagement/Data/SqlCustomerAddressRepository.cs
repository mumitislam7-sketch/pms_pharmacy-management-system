using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyApp.Core.Models;

namespace PharmacyManagement.Data
{
    public sealed class CustomerAddressInfo
    {
        public int AddressId { get; set; }
        public string Phone { get; set; }
        public string House { get; set; }
        public string Road { get; set; }
        public string District { get; set; }
        public string UpazilaPourashava { get; set; }
        public string LocationDetails { get; set; }
    }

    public class SqlCustomerAddressRepository
    {
        public CustomerAddressInfo GetLatest(int customerId)
        {
            using (var connection = SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"SELECT TOP (1) AddressId,PhoneNumber,House,Road,District,UpazilaPourashava,LocationDetails
FROM dbo.CustomerAddresses WHERE CustomerId=@customer ORDER BY IsDefault DESC,AddressId DESC;";
                command.Parameters.Add("@customer", SqlDbType.Int).Value = customerId;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new CustomerAddressInfo { AddressId=reader.GetInt32(0), Phone=reader.GetString(1), House=reader.GetString(2),
                        Road=reader.GetString(3), District=reader.GetString(4), UpazilaPourashava=reader.GetString(5), LocationDetails=reader.GetString(6) };
                }
            }
        }

        public ValidationResult Save(int customerId, string phone, string house, string road,
            string district, string upazilaPourashava, string locationDetails)
        {
            using (var connection = SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"INSERT dbo.CustomerAddresses
(CustomerId,PhoneNumber,House,Road,District,UpazilaPourashava,LocationDetails)
SELECT @customer,@phone,@house,@road,@district,@upazila,@location
WHERE EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerId=@customer AND IsActive=1);";
                command.Parameters.Add("@customer", SqlDbType.Int).Value = customerId;
                command.Parameters.Add("@phone", SqlDbType.NVarChar, 25).Value = phone.Trim();
                command.Parameters.Add("@house", SqlDbType.NVarChar, 80).Value = house.Trim();
                command.Parameters.Add("@road", SqlDbType.NVarChar, 120).Value = road.Trim();
                command.Parameters.Add("@district", SqlDbType.NVarChar, 80).Value = district.Trim();
                command.Parameters.Add("@upazila", SqlDbType.NVarChar, 100).Value = upazilaPourashava.Trim();
                command.Parameters.Add("@location", SqlDbType.NVarChar, 200).Value = locationDetails.Trim();
                connection.Open();
                return command.ExecuteNonQuery() == 1
                    ? ValidationResult.Ok("Shipping address saved.")
                    : ValidationResult.Fail("Customer account was not found.");
            }
        }
    }
}
