using System;
using System.Collections.Generic;
using Npgsql;
using TeamTrackerResponsi.Database;
using TeamTrackerResponsi.Models;

namespace TeamTrackerResponsi.Repositories
{
    public class ProyekRepository : IProyekRepository
    {
        public List<Proyek> GetAll()
        {
            var list = new List<Proyek>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand("SELECT id_proyek, nama_proyek, client, budget FROM public.proyek ORDER BY id_proyek", conn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Proyek
                {
                    Id = rd.GetInt32(0),
                    NamaProyek = rd.GetString(1),
                    Client = rd.GetString(2),
                    Budget = rd.GetDecimal(3)
                });
            }
            return list;
        }

        public (decimal budget, decimal totalGajiLain, bool cukup) CekBudget(int idProyek, decimal gajiBaru, int? excludeDevId = null)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                SELECT p.budget,
                       hitung_total_gaji_proyek(@pid, @ex),
                       cek_budget_proyek(@pid, @gaji, @ex)
                FROM public.proyek p
                WHERE p.id_proyek = @pid", conn);
            cmd.Parameters.AddWithValue("@pid", idProyek);
            cmd.Parameters.AddWithValue("@gaji", gajiBaru);
            cmd.Parameters.AddWithValue("@ex", excludeDevId.HasValue ? excludeDevId.Value : DBNull.Value);

            using var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                return (rd.GetDecimal(0), rd.GetDecimal(1), rd.GetBoolean(2));
            }
            return (0m, 0m, false);
        }
    }
}
