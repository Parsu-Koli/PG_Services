using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class MeterReading
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int PgId { get; set; }
        public string Period { get; set; } = ""; // YYYY-MM
        public long PreviousReading { get; set; }
        public long CurrentReading { get; set; }
        public long Units { get; set; }
        public decimal Rate { get; set; }
        public long TotalAmount { get; set; } // in paise
        public int RecordedBy { get; set; } // User ID
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Room? Room { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
        [JsonIgnore] public User? RecordedByUser { get; set; }
        [JsonIgnore] public ICollection<ElectricityShare> ElectricityShares { get; set; } = new List<ElectricityShare>();
    }
}
