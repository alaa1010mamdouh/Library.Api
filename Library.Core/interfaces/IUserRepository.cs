using Library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.interfaces
{
    public interface IUserRepository
    {
       public Task<IEnumerable<User>> SearchUserAsync(string searchTerm);

        public Task<IEnumerable<Books>> borrowingWithUser(int UserId);

    }
}
