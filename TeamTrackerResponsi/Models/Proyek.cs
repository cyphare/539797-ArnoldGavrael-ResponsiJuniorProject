namespace TeamTrackerResponsi.Models
{
    // Inheritance dari BaseEntity
    public class Proyek : BaseEntity
    {
        public string NamaProyek { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public decimal Budget { get; set; }

        public string DisplayText => $"{NamaProyek} (Rp {Budget:N0})";
        public override string ToString() => DisplayText;
    }
}
