namespace Library.Api.Dto
{
    public class BorrowingDto
    {
        public int Id { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public decimal? FineAmount { get; set; }

        public int BookCopyId { get; set; }

        public int UserId { get; set; }
    }
}
