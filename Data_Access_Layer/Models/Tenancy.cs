using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class Tenancy
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public int BedId { get; set; }
        public int PgId { get; set; }
        public decimal Rent { get; set; }
        public decimal DepositAmount { get; set; }
        public string DepositStatus { get; set; } = "pending"; // pending / partial / paid / returned
        public DateTime MoveInDate { get; set; }
        public DateTime? MoveOutDate { get; set; }
        public string Status { get; set; } = "active"; // active / ended / terminated
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public User? Tenant { get; set; }
        [JsonIgnore] public Bed? Bed { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
        [JsonIgnore] public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        [JsonIgnore] public ICollection<TenantDocument> Documents { get; set; } = new List<TenantDocument>();
        [JsonIgnore] public ICollection<ElectricityShare> ElectricityShares { get; set; } = new List<ElectricityShare>();
        [JsonIgnore] public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    }
}
