namespace Library.Api.Dto
{
    public class AuthorDetailsDto:AuthorDto
    {
        public int BooksCount { get; set; }
        public IEnumerable<BookDto> Books { get; set; }
    }
}
