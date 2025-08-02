namespace Library.Core.Entities
{
    public class BookReview
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }

        public int BookId { get; set; }
        public Books Book { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}