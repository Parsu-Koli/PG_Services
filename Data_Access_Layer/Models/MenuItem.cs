using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public int PgId { get; set; }
        public int DayOfWeek { get; set; } // 0-6 (Sunday-Saturday)
        public string Meal { get; set; } = ""; // breakfast / lunch / dinner
        public string ItemsText { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Pg? Pg { get; set; }
    }
}
