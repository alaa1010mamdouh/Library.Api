using Library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.interfaces
{
    public interface IBookRepository
    {
        Task<IEnumerable<Books>> SearchBooksAsync(string searchTerm);
        public Task<Books> GetBookWithDetailsAsynccc(int id);
        public  Task<IEnumerable<Books>> GetMostBorrowedBooksAsync(int count);
        Task<IEnumerable<Books>> GetAvailableBooksAsync();
        Task<IEnumerable<Books>> GetBooksByAuthorAsync(int authorId);
        Task<int> GetAvailableCopiesCountAsync(int bookId);
    }
}
