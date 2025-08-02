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
    public class ReservationRepository : GenericRepository<Reservation>, IReservationRepository
    {
        private readonly LibraryDbContext _context;
        public ReservationRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public LibraryDbContext Context { get; }

        public async Task<bool> CancelReservationAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return false;

            reservation.Status = ReservationStatus.Cancelled;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Reservation> GetReservationWithDetailsAsync(int id)
        {
            return await _context.Reservations
                .Include(r => r.Book)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public Task<IEnumerable<Reservation>> GetUserActiveReservationsAsync(int userId)
        {
            throw new NotImplementedException();
        }
    }
}
