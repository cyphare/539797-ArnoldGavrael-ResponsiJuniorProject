using System;

namespace TeamTrackerResponsi.Models
{
    // Inheritance dan Polymorphism 1: Fulltime
    public class DeveloperFulltime : Developer
    {
        private const decimal GajiPokok = 5_000_000m;
        private const decimal BonusPerSkor = 20_000m;

        public DeveloperFulltime(int id, string nama, int idProyek, int fitur, int bug)
            : base(id, nama, idProyek, "Fulltime", fitur, bug)
        {
        }

        public override int HitungSkor()
        {
            int skor = (10 * FiturSelesai) - (5 * JumlahBug);
            return Math.Max(0, skor);
        }

        public override decimal HitungTotalGaji()
        {
            return GajiPokok + (HitungSkor() * BonusPerSkor);
        }
    }
}
