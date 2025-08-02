using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Entities.Dto
{
    public class PublisherStatsDto
    {
        public int TotalBooks { get; set; }
        public decimal AverageBookPrice { get; set; }
        public int ActiveAuthorsCount { get; set; }
        public int TotalBorrowings { get; set; }
        public int AvailableBooks { get; set; }

    }
}
