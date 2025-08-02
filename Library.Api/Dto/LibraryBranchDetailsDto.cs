using Library.Core.Entities.Dto;

namespace Library.Api.Dto
{
    public class LibraryBranchDetailsDto: LibraryBranchDto
    {
        public int StaffCount { get; set; }
        public int AvailableBooksCount { get; set; }
    }
}
