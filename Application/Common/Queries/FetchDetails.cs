using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadrasatyBackend.Application.Common.Queries
{
    public class FetchDetails
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int Offset { get; set; } = 0;
        public int Take { get; set; } = 10;
        public bool IsPaged { get; set; } = true;
        public bool IsOrderAsc { get; set; } = false;
        public string? OrderBy { get; set; } = string.Empty;  // "Id"!;
        public string? FilterBy { get; set; } = string.Empty;
        public string? Filter { get; set; } = string.Empty;
        public string? ExtraParams { get; set; } = string.Empty;

        public bool IsPaginated { get; set; } = false;
        public int? itemID { get; set; }
    }
}
