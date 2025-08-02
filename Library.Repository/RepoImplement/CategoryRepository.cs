using Library.Core.Entities;
using Library.Core.interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Repository.RepoImplement
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        private readonly LibraryDbContext _context;

        public CategoryRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<Category> GetCategoryWithBooksAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Books)
                    .ThenInclude(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Include(c => c.Books)
                    .ThenInclude(b => b.Publisher)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<CategoryStatsDto> GetCategoryStatsAsync(int id)
        {
            return new CategoryStatsDto
            {
                TotalBooks = await _context.Books
                    .CountAsync(b => b.CategoryId == id),

                AvailableBooks = await _context.Books
                    .CountAsync(b => b.CategoryId == id &&
                        b.Copies.Any(c => c.Status == BookStatus.Available)),

                BorrowedCount = await _context.Borrowings
                    .CountAsync(b => b.BookCopy.Book.CategoryId == id &&
                        b.ReturnDate == null),

                ReservationsCount = await _context.Reservations
                    .CountAsync(r => r.Book.CategoryId == id &&
                        r.Status == ReservationStatus.Pending)
            };
        }

        public async Task<IEnumerable<Category>> GetTopCategoriesAsync(
            int count,
            DateTime startDate,
            DateTime endDate)
        {
            return await _context.Categories
                .Select(c => new
                {
                    Category = c,
                    BorrowingCount = _context.Borrowings
                        .Count(b => b.BookCopy.Book.CategoryId == c.Id &&
                            b.BorrowDate >= startDate &&
                            b.BorrowDate <= endDate)
                })
                .OrderByDescending(x => x.BorrowingCount)
                .Take(count)
                .Select(x => x.Category)
                .ToListAsync();
        }

        
    }
}
