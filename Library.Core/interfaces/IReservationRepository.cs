using Library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.interfaces
{
    public interface IReservationRepository:IGenericRepository<Reservation>
    {
        Task<Reservation> GetReservationWithDetailsAsync(int id);
        Task<bool> CancelReservationAsync(int id);
        Task<IEnumerable<Reservation>> GetUserActiveReservationsAsync(int userId);
    }
}
