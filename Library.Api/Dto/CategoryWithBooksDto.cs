namespace Library.Api.Dto
{
    public class CategoryWithBooksDto:BookDto
    {
        public IEnumerable<BookDto> Books { get; set; }
    }
}
