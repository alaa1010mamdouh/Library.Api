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
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        private readonly LibraryDbContext _context;

        public AuthorRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<Author> GetAuthorWithBooksAsync(int id)
        {
            return await _context.Authors
                .Include(a => a.BookAuthors)
                    .ThenInclude(ba => ba.Book)
                        .ThenInclude(b => b.Publisher)
                .Include(a => a.BookAuthors)
                    .ThenInclude(ba => ba.Book)
                        .ThenInclude(b => b.Category)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Author> GetAuthorByNameAsync(string name)
        {
            return await _context.Authors
                .FirstOrDefaultAsync(a => a.Name.ToLower() == name.ToLower());
        }

        public async Task<IEnumerable<Books>> GetAuthorBooksAsync(int authorId)
        {
            return await _context.BookAuthors
                .Where(ba => ba.AuthorId == authorId)
                .Include(ba => ba.Book)
                .Select(ba => ba.Book)
                .ToListAsync();
        }

        public async Task<int> GetAuthorBooksCountAsync(int authorId)
        {
            return await _context.BookAuthors
                .CountAsync(ba => ba.AuthorId == authorId);
        }

        public async Task<bool> AuthorHasBooksAsync(int authorId)
        {
            return await _context.BookAuthors
                .AnyAsync(ba => ba.AuthorId == authorId);
        }

        public async Task<IEnumerable<Author>> SearchAuthorsAsync(string searchTerm)
        {
            return await _context.Authors
                .Where(a => a.Name.Contains(searchTerm) ||
                           a.Biography.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<IEnumerable<Author>> GetPopularAuthorsAsync(int count)
        {
            return await _context.Authors
                .OrderByDescending(a => a.BookAuthors.Count)
                .Take(count)
                .ToListAsync();
        }

        public async Task<int> GetTotalAuthorsCountAsync()
        {
            return await _context.Authors.CountAsync();
        }


    }
}
