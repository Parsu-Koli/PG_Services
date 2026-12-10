using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";          // unique, used for OTP login
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
        public string Language { get; set; } = "hi";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
        [JsonIgnore] public ICollection<Tenancy> Tenancies { get; set; } = new List<Tenancy>();
        [JsonIgnore] public ICollection<MeterReading> MeterReadings { get; set; } = new List<MeterReading>();
        [JsonIgnore] public ICollection<Complaint> ComplaintsAssigned { get; set; } = new List<Complaint>();
        [JsonIgnore] public ICollection<ComplaintUpdate> ComplaintUpdates { get; set; } = new List<ComplaintUpdate>();
        [JsonIgnore] public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
