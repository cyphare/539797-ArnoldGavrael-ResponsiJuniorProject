using System;

namespace TeamTrackerResponsi.Models
{
    // Abstraction + Encapsulation (Private fields terhubung ke property validation)
    public abstract class Developer : BaseEntity
    {
        private string _namaDev = string.Empty;
        private int _fiturSelesai;
        private int _jumlahBug;

        public int IdProyek { get; set; }
        public string NamaProyek { get; set; } = string.Empty;
        public string StatusKontrak { get; set; } = string.Empty;

        public string NamaDev
        {
            get => _namaDev;
            set => _namaDev = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Nama developer wajib diisi!")
                : value.Trim();
        }

        public int FiturSelesai
        {
            get => _fiturSelesai;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Fitur selesai tidak boleh bernilai negatif!");
                _fiturSelesai = value;
            }
        }

        public int JumlahBug
        {
            get => _jumlahBug;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Jumlah bug tidak boleh bernilai negatif!");
                _jumlahBug = value;
            }
        }

        protected Developer(int id, string nama, int idProyek, string status, int fitur, int bug)
        {
            Id = id;
            NamaDev = nama;
            IdProyek = idProyek;
            StatusKontrak = status;
            FiturSelesai = fitur;
            JumlahBug = bug;
        }

        // Contract untuk Polymorphism Fulltime vs Freelance
        public abstract int HitungSkor();
        public abstract decimal HitungTotalGaji();
    }
}
