using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class VacancyShare
    {
        public int Id { get; set; }
        public int PgId { get; set; }
        public string PublicSlug { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Pg? Pg { get; set; }
    }
}
