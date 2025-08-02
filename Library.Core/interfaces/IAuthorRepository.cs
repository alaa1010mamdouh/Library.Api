using Library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.interfaces
{
    public interface IAuthorRepository
    {
        Task<Author> GetAuthorWithBooksAsync(int id);
        Task<Author> GetAuthorByNameAsync(string name);

        // Book Relationships
        Task<IEnumerable<Books>> GetAuthorBooksAsync(int authorId);
        Task<int> GetAuthorBooksCountAsync(int authorId);
        Task<bool> AuthorHasBooksAsync(int authorId);

        // Search & Filter
        Task<IEnumerable<Author>> SearchAuthorsAsync(string searchTerm);
        Task<IEnumerable<Author>> GetPopularAuthorsAsync(int count);

        // Statistics
        Task<int> GetTotalAuthorsCountAsync();
    }
}
