namespace Library.Core.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public ReservationStatus Status { get; set; }

        public int BookId { get; set; }
        public Books Book { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}