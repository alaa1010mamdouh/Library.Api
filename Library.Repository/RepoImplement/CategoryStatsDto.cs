namespace Library.Repository.RepoImplement
{
    public class CategoryStatsDto
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int BorrowedCount { get; set; }
        public int ReservationsCount { get; set; }
    }
}