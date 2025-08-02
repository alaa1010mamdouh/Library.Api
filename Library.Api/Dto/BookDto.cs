namespace Library.Api.Dto
{
    public class BookDto
    {
       



        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int PublishYear { get; set; }
        public string PublisherName { get; set; }
        public string CategoryName { get; set; }
        public List<string> AuthorNames { get; set; } = new();
    }
}
