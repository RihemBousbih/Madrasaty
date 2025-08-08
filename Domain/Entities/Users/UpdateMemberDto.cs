using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Users
{
    public class UpdateMemberDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Login { get; set; }
        public string? UserName { get; set; }
        public int? SchoolId { get; set; }
        public int? Status { get; set; }
        public int? State { get; set; }
        public int? Type { get; set; }
    }
}
