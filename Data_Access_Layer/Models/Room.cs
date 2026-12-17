using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class Room
    {
        public int Id { get; set; }
        public int PgId { get; set; }
        public int RoomNo { get; set; }
        public int Floor { get; set; }
        public string Type { get; set; } = ""; // AC / non-AC
        public int Capacity { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Pg? Pg { get; set; }
        [JsonIgnore] public ICollection<Bed> Beds { get; set; } = new List<Bed>();
        [JsonIgnore] public ICollection<MeterReading> MeterReadings { get; set; } = new List<MeterReading>();
        [JsonIgnore] public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    }
}
