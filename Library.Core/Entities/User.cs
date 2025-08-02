using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime RegistrationDate { get; set; }
        public UserType Type { get; set; }

        public ICollection<Borrowing> Borrowings { get; set; }
        public ICollection<BookReview> Reviews { get; set; }
        public ICollection<Reservation> Reservations { get; set; }
    }
}
