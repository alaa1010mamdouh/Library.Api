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
    public class BookRepository : GenericRepository<Books>, IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Books>> GetAvailableBooksAsync()
        {
            return await _context.Books
                .Include(b => b.Copies)
                .Where(b => b.Copies.Any(c => c.Status == BookStatus.Available))
                .ToListAsync();
        }

        // 2. الحصول على كتب مؤلف معين
        public async Task<IEnumerable<Books>> GetBooksByAuthorAsync(int authorId)
        {
            return await _context.BookAuthors
                .Where(ba => ba.AuthorId == authorId)
                .Include(ba => ba.Book)
                .ThenInclude(b => b.Publisher)
                .Select(ba => ba.Book)
                .ToListAsync();
        }

        // 3. عدد النسخ المتاحة من كتاب
        public async Task<int> GetAvailableCopiesCountAsync(int bookId)
        {
            return await _context.BookCopies
                .CountAsync(bc => bc.BookId == bookId &&
                                bc.Status == BookStatus.Available);
        }

        // 4. البحث في الكتب
        public async Task<IEnumerable<Books>> SearchBooksAsync(string searchTerm)
        {
            return await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Where(b => b.Title.Contains(searchTerm) ||
                         b.ISBN.Contains(searchTerm) ||
                         b.BookAuthors.Any(ba => ba.Author.Name.Contains(searchTerm)))
                .ToListAsync();
        }

        // 5. الكتب الأكثر إعارة
        public async Task<IEnumerable<Books>> GetMostBorrowedBooksAsync(int count)
        {
            return await _context.Books
                .Select(b => new
                {
                    Book = b,
                    BorrowingCount = _context.Borrowings
                        .Count(bor => bor.BookCopy.BookId == b.Id)
                })
                .OrderByDescending(x => x.BorrowingCount)
                .Take(count)
                .Select(x => x.Book)
                .Include(b => b.Publisher)  // Include related data if needed
                .Include(b => b.Category)
                .ToListAsync();
        }
        // 6. الحصول على كتاب مع العلاقات
        public async Task<Books> GetBookWithDetailsAsynccc(int id)
        {
            return await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Category)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Include(b => b.Copies)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
    }

}
