using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class ComplaintUpdate
    {
        public int Id { get; set; }
        public int ComplaintId { get; set; }
        public int PgId { get; set; }
        public string Status { get; set; } = ""; // new / in_progress / done
        public string Note { get; set; } = "";
        public int ByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Complaint? Complaint { get; set; }
        [JsonIgnore] public User? ByUser { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
    }
}
