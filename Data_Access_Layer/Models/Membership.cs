using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Data_Access_Layer.Models
{
    public class Membership
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PgId { get; set; }
        public Enum.UserRole Role { get; set; }
        public Enum.MembershipStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public User? User { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
    }
}
