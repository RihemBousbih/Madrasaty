using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadrasatyBackend.Application.Common.Models
{
    public class MemberFilterModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Photo { get; set; }
        public int SchoolId { get; set; }
        public string SkypeId { get; set; }
    }
}
