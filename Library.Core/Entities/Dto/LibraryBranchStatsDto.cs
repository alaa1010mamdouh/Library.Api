using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Entities.Dto
{
    public class LibraryBranchStatsDto
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int ActiveStaffMembers { get; set; }
        public int AverageDailyVisitors { get; set; }
    }
}
