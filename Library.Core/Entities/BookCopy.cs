namespace Library.Core.Entities
{
    public class BookCopy
    {
        public int Id { get; set; }
        public string Barcode { get; set; }
        public BookStatus Status { get; set; }
        public DateTime AcquiredDate { get; set; }

        public int LibraryBranchId { get; set; }
        public LibraryBranch LibraryBranch { get; set; }
        public int BookId { get; set; }
        public Books Book { get; set; }

        public ICollection<Borrowing> Borrowings { get; set; }
    }
}