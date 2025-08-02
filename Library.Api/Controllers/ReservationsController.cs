using AutoMapper;
using Library.Api.Dto;
using Library.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{

    public class ReservationsController : ApiBaseController
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly IMapper _mapper;

        public ReservationsController(
            IReservationRepository reservationRepo,
            IMapper mapper)
        {
            _reservationRepo = reservationRepo;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ReservationDto>> GetById(int id)
        {
            var reservation = await _reservationRepo.GetReservationWithDetailsAsync(id);
            if (reservation == null) return NotFound();

            return _mapper.Map<ReservationDto>(reservation);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _reservationRepo.CancelReservationAsync(id);
            return result ? NoContent() : NotFound();
        }


    }
}
