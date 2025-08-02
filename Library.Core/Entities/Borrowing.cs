namespace Library.Core.Entities
{
    public class Borrowing
    {
        public int Id { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal? FineAmount { get; set; }
        public int BookCopyId { get; set; }
        public BookCopy BookCopy { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}