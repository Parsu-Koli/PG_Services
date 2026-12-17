using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class TenantDocument
    {
        public int Id { get; set; }
        public int TenancyId { get; set; }
        public int PgId { get; set; }
        public string Type { get; set; } = ""; // id_proof / photo / agreement / police_verification
        public string FileUrl { get; set; } = "";
        public bool Verified { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Tenancy? Tenancy { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
    }
}
