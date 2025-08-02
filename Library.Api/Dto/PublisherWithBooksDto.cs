namespace Library.Api.Dto
{
    public class PublisherWithBooksDto:PublisherDto
    {
        public IEnumerable<BookDto> Books { get; set; }
    }
}
