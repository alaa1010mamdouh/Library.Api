using Library.Core.Entities;
using Library.Core.Entities.Dto;
using Library.Core.interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Repository.RepoImplement
{
    public class LibraryBranchRepository : GenericRepository<LibraryBranch>, ILibraryBranchRepository
    {
        private readonly LibraryDbContext _context;

        public LibraryBranchRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        

        public async Task<IEnumerable<BookCopy>> GetAvailableBooksAsync(int branchId, string searchTerm)
        {
            return await _context.BookCopies
                .Where(c => c.LibraryBranchId == branchId &&
                           c.Status == BookStatus.Available &&
                           (string.IsNullOrEmpty(searchTerm) ||
                            c.Book.Title.Contains(searchTerm)))
                .Include(c => c.Book)
                .ToListAsync();
        }
        public async Task<LibraryBranchStatsDto> GetBranchStatsAsync(int id)
        {
            return await _context.LibraryBranches
                .Where(b => b.Id == id)
                .Select(b => new LibraryBranchStatsDto
                {
                    TotalBooks = b.BookCopies.Count,
                    AvailableBooks = b.BookCopies.Count(c => c.Status == BookStatus.Available),
                    ActiveStaffMembers = b.StaffMembers.Count,
                    AverageDailyVisitors = 10

                }).FirstOrDefaultAsync();
        }





        public async Task<LibraryBranch> GetBranchWithStaffAsync(int id)
        {
            return await _context.LibraryBranches
                .Include(b => b.StaffMembers)
                    .ThenInclude(s => s.User) // إذا كان StaffMember له علاقة مع User
                .Include(b => b.StaffMembers)
                    .ThenInclude(s => s.LibraryBranch) // إذا كنت تحتاج تفاصيل الفرع
                .Where(b => b.Id == id)
                .AsSplitQuery() // لتحسين الأداء مع Includes متعددة
                .FirstOrDefaultAsync();
        }
    }
}
