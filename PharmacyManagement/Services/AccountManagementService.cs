using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Data;
using PharmacyApp.Core.Models;

namespace PharmacyApp.Core.Services
{
    public class AccountManagementService
    {
        private static string Table(Role role)
        {
            if (role == Role.Customer) return "Customers";
            if (role == Role.Pharmacist) return "Pharmacists";
            throw new ArgumentException("Admin account management is not available here.");
        }

        public List<User> GetAccounts(Role role)
        {
            string table = Table(role);
            string idColumn = role == Role.Customer ? "CustomerId" : "PharmacistId";
            var users = new List<User>();
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT " + idColumn + ", FullName, Username, IsActive FROM dbo." + table + " ORDER BY FullName;";
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                        users.Add(new User { UserId = reader.GetInt32(0), FullName = reader.GetString(1),
                            Username = reader.GetString(2), IsActive = reader.GetBoolean(3), Role = role });
            }
            return users;
        }

        public ValidationResult Add(Role role, string username, string password, string fullName)
        {
            string table;
            try { table = Table(role); }
            catch (ArgumentException ex) { return ValidationResult.Fail(ex.Message); }
            username = (username ?? "").Trim();
            if (username.Length == 0 || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrEmpty(password))
                return ValidationResult.Fail("All fields are required.");
            byte[] hash;
            using (var sha = SHA256.Create()) hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            try
            {
                using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "INSERT dbo." + table + "(FullName,Username,PasswordHash) VALUES(@name,@username,@hash);";
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = fullName.Trim();
                    command.Parameters.Add("@username", SqlDbType.NVarChar, 254).Value = username;
                    command.Parameters.Add("@hash", SqlDbType.VarBinary, 256).Value = hash;
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                return ValidationResult.Ok(role + " account added.");
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return ValidationResult.Fail("That username is already taken.");
            }
        }

        public ValidationResult Deactivate(int id, Role role)
        {
            string table;
            try { table = Table(role); }
            catch (ArgumentException ex) { return ValidationResult.Fail(ex.Message); }
            string idColumn = role == Role.Customer ? "CustomerId" : "PharmacistId";
            using (var connection = PharmacyManagement.Data.SqlConnectionFactory.Create())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "UPDATE dbo." + table + " SET IsActive=0 WHERE " + idColumn + "=@id AND IsActive=1;";
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                return command.ExecuteNonQuery() == 1 ? ValidationResult.Ok("Account deactivated.")
                    : ValidationResult.Fail("Active account not found.");
            }
        }
    }
}
