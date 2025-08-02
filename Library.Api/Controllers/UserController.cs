using AutoMapper;
using Library.Api.Dto;
using Library.Core;
using Library.Core.Entities;
using Library.Core.interfaces;
using Library.Repository.RepoImplement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{

    public class UserController : ApiBaseController
    {
        private readonly IGenericRepository<User> _repo;
        private readonly IMapper _mapper;
        private readonly ILogger<User> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _user;

        public UserController(IGenericRepository<User> Repo,
            IMapper mapper, ILogger<User> logger, IUnitOfWork unitOfWork, IUserRepository user)
        {
            _repo = Repo;
            _mapper = mapper;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _user = user;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
        {
            try
            {
                var users = await _repo.GetAllAsync();
                return Ok(_mapper.Map<IEnumerable<UserDto>>(users));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserById(int id)
        {
            try
            {
                var user = await _repo.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }
                return Ok(_mapper.Map<UserDto>(user));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUser(UserDto userDto)
        {
            try
            {
                if (userDto == null)
                {
                    return BadRequest("User data is null");
                }
                var user = _mapper.Map<User>(userDto);
                await _unitOfWork.Repository<User>().AddAsync(user);
                await _unitOfWork.CompleteAsync();
                return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, _mapper.Map<UserDto>(user));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPost("{id}")]
        public async Task<ActionResult<UserDto>> UpdateUser(int id, UserDto userDto)
        {
            try
            {
                if (id != userDto.Id)
                {
                    return BadRequest("User ID mismatch");
                }
                var user = await _repo.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }
                _mapper.Map(userDto, user);
                await _unitOfWork.Repository<User>().UpdateAsync(user);
                await _unitOfWork.CompleteAsync();
                return Ok(_mapper.Map<UserDto>(user));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            try
            {
                var User = await _repo.GetByIdAsync(id);
                if (User == null)
                {
                    return NotFound();
                }



                await _unitOfWork.Repository<User>().RemoveAsync(User);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting author with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{Borrowing}")]
        public async Task<ActionResult<BookDto>> BorrowBook(int id)
        {
            try
            {
                var user = await _repo.GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }
                


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting books for User with id {id}");
                return StatusCode(500, "Internal server error");
            }
            var borrow=_user.borrowingWithUser;
                return Ok(borrow);
        }



        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<UserDto>>> SearchAuthors([FromQuery] string term)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term))
                {
                    return BadRequest("Search term is required");
                }

                var user = await _user.SearchUserAsync(term);
                return Ok(_mapper.Map<IEnumerable<UserDto>>(user));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error searching authors with term {term}");
                return StatusCode(500, "Internal server error");
            }

        }
    }
}
