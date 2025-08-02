using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Entities
{
    public class Books
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ISBN { get; set; }
        public int PublishYear { get; set; }
        public int Pages { get; set; }
        public string Language { get; set; }
        public int Edition { get; set; }
        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public decimal Price { get; set; }

        public ICollection<BookAuthor> BookAuthors { get; set; }
        public ICollection<BookCopy> Copies { get; set; }
        public ICollection<BookReview> Reviews { get; set; }

    }
}
