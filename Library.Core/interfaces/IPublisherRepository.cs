using Library.Core.Entities;
using Library.Core.Entities.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.interfaces
{
    public interface IPublisherRepository: IGenericRepository<Publisher>
    {

        Task<Publisher> GetPublisherWithBooksAsync(int id);
        Task<PublisherStatsDto> GetPublisherStatsAsync(int id);
        Task<IEnumerable<Publisher>> GetTopActivePublishersAsync(
            int count,
            DateTime startDate,
            DateTime endDate);

    }
}
