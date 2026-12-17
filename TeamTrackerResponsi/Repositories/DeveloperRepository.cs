using System;
using System.Data;
using Npgsql;
using TeamTrackerResponsi.Database;
using TeamTrackerResponsi.Models;

namespace TeamTrackerResponsi.Repositories
{
    public class DeveloperRepository : IDeveloperRepository
    {
        public DataTable GetAllWithMetrics()
        {
            var dt = new DataTable();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand("SELECT * FROM dev_select()", conn);
            using var da = new NpgsqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        public bool Insert(Developer d) => ExecuteScalarStatus(
            "SELECT dev_insert(@pid, @nama, @status, @fitur, @bug)",
            new NpgsqlParameter("@pid", d.IdProyek),
            new NpgsqlParameter("@nama", d.NamaDev),
            new NpgsqlParameter("@status", d.StatusKontrak),
            new NpgsqlParameter("@fitur", d.FiturSelesai),
            new NpgsqlParameter("@bug", d.JumlahBug));

        public bool Update(Developer d) => ExecuteScalarStatus(
            "SELECT dev_update(@id, @pid, @nama, @status, @fitur, @bug)",
            new NpgsqlParameter("@id", d.Id),
            new NpgsqlParameter("@pid", d.IdProyek),
            new NpgsqlParameter("@nama", d.NamaDev),
            new NpgsqlParameter("@status", d.StatusKontrak),
            new NpgsqlParameter("@fitur", d.FiturSelesai),
            new NpgsqlParameter("@bug", d.JumlahBug));

        public bool Delete(int idDev) => ExecuteScalarStatus(
            "SELECT dev_delete(@id)",
            new NpgsqlParameter("@id", idDev));

        private static bool ExecuteScalarStatus(string sql, params NpgsqlParameter[] parameters)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            object? res = cmd.ExecuteScalar();
            return res != null && Convert.ToInt32(res) == 1;
        }
    }
}
