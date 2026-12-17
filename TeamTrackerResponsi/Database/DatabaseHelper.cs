using System;
using System.Data;
using Npgsql;

namespace TeamTrackerResponsi.Database
{
    public static class DatabaseHelper
    {
    
        public static string ConnectionString { get; } =
            "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=teamtracker2";

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using var conn = GetConnection();
                errorMessage = string.Empty;
                return conn.State == ConnectionState.Open;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
