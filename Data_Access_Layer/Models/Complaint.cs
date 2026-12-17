using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class Complaint
    {
        public int Id { get; set; }
        public int TenancyId { get; set; }
        public int RoomId { get; set; }
        public int PgId { get; set; }
        public string Category { get; set; } = "";
        public string Description { get; set; } = "";
        public string? PhotoUrl { get; set; }
        public string Status { get; set; } = "new"; // new / in_progress / done
        public int? AssignedTo { get; set; } // User ID
        public DateTime? ResolvedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Tenancy? Tenancy { get; set; }
        [JsonIgnore] public Room? Room { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
        [JsonIgnore] public User? AssignedToUser { get; set; }
        [JsonIgnore] public ICollection<ComplaintUpdate> Updates { get; set; } = new List<ComplaintUpdate>();
    }
}
