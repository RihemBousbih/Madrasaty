using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Users
{
    public class CreateMemberDto
    {
        public int? SchoolId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; }
        public bool? Female { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Type { get; set; }
    }
}
