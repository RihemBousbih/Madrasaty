using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadrasatyBackend.Application.Common.Models
{
    public class PresenceModel
    {
        public int SeanceId { get; set; }
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public bool? Present { get; set; }
    }
}
