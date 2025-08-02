using Library.Core.Entities;

namespace Library.Api.Dto
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public DateTime ReservationDate { get; set; }
        public ReservationStatus Status { get; set; }
        public BookDto Book { get; set; }  // يتم تعبئتها تلقائياً عبر الـ Repository
        public UserDto User { get; set; }
    }
}
