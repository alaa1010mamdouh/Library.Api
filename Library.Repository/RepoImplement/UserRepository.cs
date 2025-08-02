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
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly LibraryDbContext _context;

        public UserRepository(LibraryDbContext context) : base(context)
        {
           _context = context;
        }

        public async Task<IEnumerable<Books>> borrowingWithUser(int UserId)
        {
         return (IEnumerable<Books>)await _context.Users.Where(id => id.Id == UserId).
                Include(o => o.Borrowings).Select(o=>o.Borrowings).ToListAsync();
            




        }
       

          async  Task<IEnumerable<User>> IUserRepository.SearchUserAsync(string searchTerm)
        {
            return await _context.Users
                 .Where(a => a.FirstName.Contains(searchTerm) ||
                            a.LastName.Contains(searchTerm))
                 .ToListAsync();
        }
    }
}
