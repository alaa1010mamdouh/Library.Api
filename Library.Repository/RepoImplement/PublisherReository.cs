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
    public class PublisherReository : GenericRepository<Publisher>, IPublisherRepository
    {
        private readonly LibraryDbContext _context;

        public PublisherReository(LibraryDbContext context) : base(context)
        {
            _context = context;

        }
        public async Task<Publisher> GetPublisherWithBooksAsync(int id)
        {
            return await _context.Publishers
                .Include(p => p.Books)
                    .ThenInclude(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Include(p => p.Books)
                    .ThenInclude(b => b.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PublisherStatsDto> GetPublisherStatsAsync(int id)
        {
            var stats = await _context.Publishers
                .Where(p => p.Id == id)
                .Select(p => new PublisherStatsDto
                {
                    TotalBooks = p.Books.Count,
                    AverageBookPrice = p.Books.Average(b => b.Price),
                    ActiveAuthorsCount = p.Books
                        .SelectMany(b => b.BookAuthors.Select(ba => ba.Author))
                        .Distinct()
                        .Count(),
                    TotalBorrowings = p.Books
                        .SelectMany(b => b.Copies)
                        .SelectMany(c => c.Borrowings)
                        .Count(),
                    AvailableBooks = p.Books
                        .SelectMany(b => b.Copies)
                        .Count(c => c.Status == BookStatus.Available)
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return stats ?? new PublisherStatsDto();
        }

        public async Task<IEnumerable<Publisher>> GetTopActivePublishersAsync(
            int count,
            DateTime startDate,
            DateTime endDate)
        {
            return await _context.Publishers
                .Select(p => new
                {
                    Publisher = p,
                    ActivityScore = p.Books
                        .SelectMany(b => b.Copies)
                        .SelectMany(c => c.Borrowings)
                        .Where(b => b.BorrowDate >= startDate && b.BorrowDate <= endDate)
                        .Count()
                })
                .OrderByDescending(x => x.ActivityScore)
                .Take(count)
                .Select(x => x.Publisher)
                .Include(p => p.Books.Take(5)) // Include first 5 books for preview
                .AsNoTracking()
                .ToListAsync();
        }
    }

}