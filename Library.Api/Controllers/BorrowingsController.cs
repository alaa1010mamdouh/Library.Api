using AutoMapper;
using Library.Api.Dto;
using Library.Core.Entities;
using Library.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
   
    public class BorrowingsController : ApiBaseController
    {
        private readonly IBorrowingRepository _borrowingRepo;
        private readonly IGenericRepository<BookCopy> _bookCopyRepo;
        private readonly IGenericRepository<User> _userRepo;
        private readonly IGenericRepository<Borrowing> _repoo;
        private readonly IMapper _mapper;
        private readonly ILogger<BorrowingsController> _logger;

        public BorrowingsController(
            IBorrowingRepository borrowingRepo,
            IGenericRepository<BookCopy> bookCopyRepo,
            IGenericRepository<User> userRepo,
            IGenericRepository<Borrowing>Repoo,
            IMapper mapper,
            ILogger<BorrowingsController> logger)
        {
            _borrowingRepo = borrowingRepo;
            _bookCopyRepo = bookCopyRepo;
            _userRepo = userRepo;
            _repoo = Repoo;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetAll()
        {
            var borrowings = await _repoo.GetAllWithIncludesAsync(
                b => b.BookCopy,
                b => b.User);

            return Ok (_mapper.Map<IEnumerable<BorrowingDto>>(borrowings));
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<BorrowingDetailsDto>> GetById(int id)
        {
            var borrowing = await _borrowingRepo.GetByIdWithIncludesAsync(id,
                b => b.BookCopy,
                b => b.User);

            if (borrowing == null) return NotFound();

            return _mapper.Map<BorrowingDetailsDto>(borrowing);
        }

        [HttpPost]
        public async Task<ActionResult<BorrowingDto>> Create([FromBody] CreateBorrowingDto dto)
        {
            try
            {
                // التحقق من توفر النسخة
                var bookCopy = await _bookCopyRepo.GetByIdAsync(dto.BookCopyId);
                if (bookCopy?.Status != BookStatus.Available)
                    return BadRequest("Book copy not available");

                // التحقق من وجود العضو
                if (!await _userRepo.ExistsAsync(dto.UserId))
                    return BadRequest("User not found");

                // إنشاء سجل الإعارة
                var borrowing = new Borrowing
                {
                    BookCopyId = dto.BookCopyId,
                    UserId = dto.UserId,
                    BorrowDate = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow.AddDays(14)
                };

                await _borrowingRepo.AddAsync(borrowing);

                // تحديث حالة النسخة
                bookCopy.Status = BookStatus.Borrowed;
                await _bookCopyRepo.UpdateAsync(bookCopy);

                return CreatedAtAction(nameof(GetById),
                    new { id = borrowing.Id },
                    _mapper.Map<BorrowingDto>(borrowing));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating borrowing");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("{id}/return")]
        public async Task<IActionResult> Return(int id)
        {
            var borrowing = await _borrowingRepo.GetByIdWithIncludesAsync(id,
                 b => b.BookCopy,
                 b => b.User);

            if (borrowing == null) return NotFound();
            if (borrowing.ReturnDate != null) return BadRequest("Already returned");

            borrowing.ReturnDate = DateTime.UtcNow;
            borrowing.BookCopy.Status = BookStatus.Available;

            await _borrowingRepo.UpdateAsync(borrowing);
            await _bookCopyRepo.UpdateAsync(borrowing.BookCopy);

            return NoContent();
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetOverdue()
        {
            var overdue = await _borrowingRepo.GetOverdueBorrowingsAsync();
            return Ok(_mapper.Map<IEnumerable<BorrowingDto>>(overdue));
        }
    }
}
