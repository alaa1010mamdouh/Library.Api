using AutoMapper;
using Library.Api.Dto;
using Library.Core;
using Library.Core.Entities;
using Library.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
   
    public class BooksController : ApiBaseController
    {
        private readonly IGenericRepository<Books> _repository;
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<BooksController> _logger;

        public BooksController(
            IGenericRepository<Books>Repository,
            IBookRepository bookRepository,
            IMapper mapper,
            ILogger<BooksController> logger)
          
       
        {
            _repository = Repository;
            _bookRepository = bookRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // GET api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAllBooks()
        {
            try
            {
                var books = await _repository.GetAllWithIncludesAsync(
                    b => b.Publisher,
                    b => b.Category,
                    b => b.BookAuthors.Select(ba => ba.Author));

                return Ok(_mapper.Map<IEnumerable<BookDto>>(books));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all books");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET api/books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDetailsDto>> GetBookById(int id)
        {
            try
            {
                var book = await _bookRepository.GetBookWithDetailsAsynccc(id);

                if (book == null)
                {
                    return NotFound();
                }

                return Ok(_mapper.Map<BookDetailsDto>(book));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting book with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        // POST api/books
        [HttpPost]
        public async Task<ActionResult<BookDto>> CreateBook([FromBody] CreateBookDto createBookDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var book = _mapper.Map<Books>(createBookDto);
                await _repository.AddAsync(book);

                // Handle authors
                foreach (var authorId in createBookDto.AuthorIds)
                {
                    book.BookAuthors.Add(new BookAuthor { BookId = book.Id, AuthorId = authorId });
                }

                await _repository.UpdateAsync(book);

                var bookDto = _mapper.Map<BookDto>(book);
                return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, bookDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT api/books/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDto updateBookDto)
        {
            try
            {
                if (id != updateBookDto.Id)
                {
                    return BadRequest("ID mismatch");
                }

                var book = await _repository.GetByIdAsync(id);
                if (book == null)
                {
                    return NotFound();
                }

                _mapper.Map(updateBookDto, book);
                await _repository.UpdateAsync(book);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating book with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE api/books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            try
            {
                var book = await _repository.GetByIdAsync(id);
                if (book == null)
                {
                    return NotFound();
                }

                await _repository.RemoveAsync(book);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting book with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET api/books/available
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAvailableBooks()
        {
            try
            {
                var books = await _bookRepository.GetAvailableBooksAsync();
                return Ok(_mapper.Map<IEnumerable<BookDto>>(books));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available books");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET api/books/top-borrowed?count=5
        [HttpGet("top-borrowed")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetTopBorrowedBooks([FromQuery] int count = 5)
        {
            try
            {
                var books = await _bookRepository.GetMostBorrowedBooksAsync(count);
                return Ok(_mapper.Map<IEnumerable<BookDto>>(books));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting top borrowed books");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET api/books/search?term=query
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<BookDto>>> SearchBooks([FromQuery] string term)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term))
                {
                    return BadRequest("Search term is required");
                }

                var books = await _bookRepository.SearchBooksAsync(term);
                return Ok(_mapper.Map<IEnumerable<BookDto>>(books));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error searching books with term {term}");
                return StatusCode(500, "Internal server error");
            }
        }


    }
}
