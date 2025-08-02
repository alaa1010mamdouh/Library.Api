using Library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.interfaces
{
    public interface ICategoryRepository: IGenericRepository<Category>
    {
        Task<Category> GetCategoryWithBooksAsync(int id);
       
        Task<IEnumerable<Category>> GetTopCategoriesAsync(
            int count,
            DateTime startDate,
            DateTime endDate);

    }
}
