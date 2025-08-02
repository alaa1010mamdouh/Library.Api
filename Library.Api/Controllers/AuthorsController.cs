using AutoMapper;
using Library.Api.Dto;
using Library.Core.Entities;
using Library.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{

    public class AuthorsController : ApiBaseController
    {
        private readonly IGenericRepository<Author> _repository;
        private readonly IAuthorRepository _authorRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthorsController> _logger;

        public AuthorsController(
            IGenericRepository<Author> Repository,
            IAuthorRepository authorRepository,
            IMapper mapper,
            ILogger<AuthorsController> logger)
        {
            _repository = Repository;
            _authorRepository = authorRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // GET api/authors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAllAuthors()
        {
            try
            {
                var authors = await _repository.GetAllAsync();
                return Ok(_mapper.Map<IEnumerable<AuthorDto>>(authors));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all authors");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET api/authors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDetailsDto>> GetAuthorById(int id)
        {
            try
            {
                var author = await _authorRepository.GetAuthorWithBooksAsync(id);

                if (author == null)
                {
                    return NotFound();
                }

                return Ok(_mapper.Map<AuthorDetailsDto>(author));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting author with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        // POST api/authors
        [HttpPost]
        public async Task<ActionResult<AuthorDto>> CreateAuthor([FromBody] CreateAuthorDto createAuthorDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if author with same name already exists
                var existingAuthor = await _authorRepository.GetAuthorByNameAsync(createAuthorDto.Name);
                if (existingAuthor != null)
                {
                    return Conflict("Author with this name already exists");
                }

                var author = _mapper.Map<Author>(createAuthorDto);
                await _repository.AddAsync(author);

                var authorDto = _mapper.Map<AuthorDto>(author);
                return CreatedAtAction(nameof(GetAuthorById), new { id = author.Id }, authorDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating author");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT api/authors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, [FromBody] UpdateAuthorDto updateAuthorDto)
        {
            try
            {
                if (id != updateAuthorDto.Id)
                {
                    return BadRequest("ID mismatch");
                }

                var author = await _repository.GetByIdAsync(id);
                if (author == null)
                {
                    return NotFound();
                }

                _mapper.Map(updateAuthorDto, author);
                await _repository.UpdateAsync(author);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating author with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE api/authors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            try
            {
                var author = await _repository.GetByIdAsync(id);
                if (author == null)
                {
                    return NotFound();
                }

                // Check if author has books
                if (await _authorRepository.AuthorHasBooksAsync(id))
                {
                    return BadRequest("Cannot delete author with existing books");
                }

                await _repository.RemoveAsync(author);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting author with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET api/authors/5/books
        [HttpGet("{id}/books")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAuthorBooks(int id)
        {
            try
            {
                var books = await _authorRepository.GetAuthorBooksAsync(id);
                return Ok(_mapper.Map<IEnumerable<BookDto>>(books));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting books for author with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET api/authors/popular?count=5
        [HttpGet("popular")]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetPopularAuthors([FromQuery] int count = 5)
        {
            try
            {
                var authors = await _authorRepository.GetPopularAuthorsAsync(count);
                return Ok(_mapper.Map<IEnumerable<AuthorDto>>(authors));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting popular authors");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET api/authors/search?term=j.k.
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> SearchAuthors([FromQuery] string term)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term))
                {
                    return BadRequest("Search term is required");
                }

                var authors = await _authorRepository.SearchAuthorsAsync(term);
                return Ok(_mapper.Map<IEnumerable<AuthorDto>>(authors));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error searching authors with term {term}");
                return StatusCode(500, "Internal server error");
            }



        }
    }
}