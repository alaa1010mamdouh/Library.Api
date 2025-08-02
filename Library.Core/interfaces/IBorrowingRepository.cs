using Library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.interfaces
{
    public interface IBorrowingRepository: IGenericRepository<Borrowing>
    {
        Task<Borrowing> GetActiveBorrowingAsync(int bookCopyId);
    
        Task<bool> IsBookCopyBorrowed(int bookCopyId);
        Task<int> GetUserActiveBorrowingsCount(int userId);

        Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync();
       
    }
}
