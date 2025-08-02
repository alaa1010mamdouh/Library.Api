namespace Library.Api.Dto
{
    public class PublisherStatsDto
    {
        public int TotalBooks { get; set; }
        public decimal AverageBookPrice { get; set; }
        public int ActiveAuthorsCount { get; set; }
    }
}
