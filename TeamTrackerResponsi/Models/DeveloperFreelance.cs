using System;

namespace TeamTrackerResponsi.Models
{
    // Inheritance dan Polymorphism 2: Freelance
    public class DeveloperFreelance : Developer
    {
        public DeveloperFreelance(int id, string nama, int idProyek, int fitur, int bug)
            : base(id, nama, idProyek, "Freelance", fitur, bug)
        {
        }

        public override int HitungSkor()
        {
            // Error Handling: Cegah DivideByZeroException
            if (FiturSelesai == 0)
            {
                return 0;
            }

            double rasio = (2.0 * JumlahBug) / (3.0 * FiturSelesai);
            int skor = (int)Math.Round(100.0 * (1.0 - rasio), MidpointRounding.AwayFromZero);
            return Math.Max(0, skor);
        }

        public override decimal HitungTotalGaji()
        {
            int skor = HitungSkor();
            decimal tarifPerFitur = skor >= 80
                ? 500_000m
                : (skor >= 50 ? 400_000m : 250_000m);
            return FiturSelesai * tarifPerFitur;
        }
    }
}
