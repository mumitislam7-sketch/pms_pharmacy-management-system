using System;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace PharmacyManagement.Data
{
    /// <summary>Creates connections using the PharmacyDb entry in App.config.</summary>
    public static class SqlConnectionFactory
    {
        public static SqlConnection Create()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["PharmacyDb"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new InvalidOperationException("Connection string 'PharmacyDb' is missing from App.config.");

            return new SqlConnection(settings.ConnectionString);
        }
    }
}
