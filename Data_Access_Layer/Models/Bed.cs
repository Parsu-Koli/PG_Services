using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class Bed
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int PgId { get; set; }
        public string BedLabel { get; set; } = "";
        public decimal MonthlyRent { get; set; }
        public string Status { get; set; } = "vacant"; // vacant / occupied / reserved / notice
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Room? Room { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
        [JsonIgnore] public ICollection<Tenancy> Tenancies { get; set; } = new List<Tenancy>();
    }
}
