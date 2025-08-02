namespace Library.Api.Dto
{
    public class LibraryBranchStatsDto
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int StaffMembers { get; set; }
        public int ActiveBorrowings { get; set; }
    }
}
