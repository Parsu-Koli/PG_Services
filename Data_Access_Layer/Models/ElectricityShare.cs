using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class ElectricityShare
    {
        public int Id { get; set; }
        public int MeterReadingId { get; set; }
        public int TenancyId { get; set; }
        public int PgId { get; set; }
        public long Amount { get; set; } // in paise
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public MeterReading? MeterReading { get; set; }
        [JsonIgnore] public Tenancy? Tenancy { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
    }
}
