using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class Pg
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public string Pincode { get; set; } = "";
        public int OwnerId { get; set; }
        public int RentDueDay { get; set; } = 1;          // 1 to 28
        public decimal ElectricityRatePerUnit { get; set; }
        public decimal? LateFeePerDay { get; set; }
        public string? ContactPhone { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public User? Owner { get; set; }
        [JsonIgnore] public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
        [JsonIgnore] public ICollection<Room> Rooms { get; set; } = new List<Room>();
        [JsonIgnore] public ICollection<Bed> Beds { get; set; } = new List<Bed>();
        [JsonIgnore] public ICollection<Tenancy> Tenancies { get; set; } = new List<Tenancy>();
        [JsonIgnore] public ICollection<TenantDocument> Documents { get; set; } = new List<TenantDocument>();
        [JsonIgnore] public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        [JsonIgnore] public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        [JsonIgnore] public ICollection<MeterReading> MeterReadings { get; set; } = new List<MeterReading>();
        [JsonIgnore] public ICollection<ElectricityShare> ElectricityShares { get; set; } = new List<ElectricityShare>();
        [JsonIgnore] public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
        [JsonIgnore] public ICollection<ComplaintUpdate> ComplaintUpdates { get; set; } = new List<ComplaintUpdate>();
        [JsonIgnore] public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
        [JsonIgnore] public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        [JsonIgnore] public ICollection<VacancyShare> VacancyShares { get; set; } = new List<VacancyShare>();
    }
}
