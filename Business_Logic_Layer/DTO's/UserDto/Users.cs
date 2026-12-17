using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Logic_Layer.DTO_s
{
    public class Users
    {
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";          // unique, used for OTP login
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
        public string Language { get; set; } = "hi";
    }
}
