using Library.Core.Entities;
using Library.Core.Entities.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.interfaces
{
    public interface ILibraryBranchRepository
    {
        Task<LibraryBranchStatsDto> GetBranchStatsAsync(int id);
        Task<IEnumerable<BookCopy>> GetAvailableBooksAsync(int branchId, string searchTerm);
        Task<LibraryBranch> GetBranchWithStaffAsync(int id);
    }
}
