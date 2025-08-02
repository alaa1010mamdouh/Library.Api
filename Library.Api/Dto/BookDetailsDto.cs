namespace Library.Api.Dto
{
    public class BookDetailsDto:BookDto
    {
        public string Description { get; set; }
        public int Pages { get; set; }
        public List<AuthorDto> Authors { get; set; } = new();
    }
}
