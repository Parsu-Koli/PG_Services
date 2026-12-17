using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PgId { get; set; }
        public string Channel { get; set; } = ""; // push / sms / whatsapp
        public string Type { get; set; } = "";
        public string Payload { get; set; } = ""; // JSON string
        public DateTime? SentAt { get; set; }
        public string Status { get; set; } = "pending"; // pending / sent / failed
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public User? User { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
    }
}
