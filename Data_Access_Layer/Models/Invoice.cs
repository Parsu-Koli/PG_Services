using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public int TenancyId { get; set; }
        public int PgId { get; set; }
        public string Period { get; set; } = ""; // YYYY-MM
        public long RentAmount { get; set; } // in paise
        public long ElectricityAmount { get; set; } // in paise
        public long Total { get; set; } // in paise
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "pending"; // pending / partial / paid / late
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Tenancy? Tenancy { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
        [JsonIgnore] public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
