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
    public class BorrowingRepository : GenericRepository<Borrowing>, IBorrowingRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowingRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }



        public async Task<Borrowing> GetActiveBorrowingAsync(int bookCopyId)
        {
            return await _context.Borrowings
                .Include(b => b.BookCopy)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b =>
                    b.BookCopyId == bookCopyId &&
                    b.ReturnDate == null);
        }

        public async Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync()
        {
            return await _context.Borrowings
                .Where(b =>
                    b.ReturnDate == null &&
                    b.DueDate < DateTime.UtcNow)
                .Include(b => b.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(b => b.User)
                .ToListAsync();
        }

        public async Task<bool> IsBookCopyBorrowed(int bookCopyId)
        {
            return await _context.Borrowings
                .AnyAsync(b =>
                    b.BookCopyId == bookCopyId &&
                    b.ReturnDate == null);
        }

        public async Task<int> GetUserActiveBorrowingsCount(int userId)
        {
            return await _context.Borrowings
                .CountAsync(b =>
                    b.UserId == userId &&
                    b.ReturnDate == null);
        }

        // وظائف إضافية مميزة
        public async Task<IEnumerable<Borrowing>> GetUserBorrowingHistoryAsync(int userId)
        {
            return await _context.Borrowings
                .Where(b => b.UserId == userId)
                .Include(b => b.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();
        }

        public async Task<bool> RenewBorrowingAsync(int borrowingId, DateTime newDueDate)
        {
            var borrowing = await _context.Borrowings.FindAsync(borrowingId);
            if (borrowing == null || borrowing.ReturnDate != null)
                return false;

            borrowing.DueDate = newDueDate;
            await _context.SaveChangesAsync();
            return true;

        }




       

    }
}
