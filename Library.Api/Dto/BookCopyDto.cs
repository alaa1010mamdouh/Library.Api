using Library.Core.Entities;

namespace Library.Api.Dto
{
    public class BookCopyDto
    {
        public int Id { get; set; }
        public string Barcode { get; set; }
        public BookStatus Status { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
    }
}
