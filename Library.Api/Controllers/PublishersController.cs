using AutoMapper;
using Library.Api.Dto;
using Library.Core.Entities;
using Library.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
    
    public class PublishersController : ApiBaseController
    {
        private readonly IGenericRepository<Publisher> _genericRepo;
        private readonly IPublisherRepository _publisherRepo;
        private readonly IMapper _mapper;
        private readonly ILogger<PublishersController> _logger;

        public PublishersController(
            IGenericRepository<Publisher> genericRepo,
            IPublisherRepository publisherRepo,
            IMapper mapper,
            ILogger<PublishersController> logger)
        {
            _genericRepo = genericRepo;
            _publisherRepo = publisherRepo;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet("{id}/with-books")]
        [ProducesResponseType(typeof(PublisherWithBooksDto), 200)]
        public async Task<IActionResult> GetWithBooks(int id)
        {
            var publisher = await _publisherRepo.GetPublisherWithBooksAsync(id);
            if (publisher == null) return NotFound();

            return Ok(_mapper.Map<PublisherWithBooksDto>(publisher));
        }
        [HttpGet("{id}/stats")]
        [ProducesResponseType(typeof(PublisherStatsDto), 200)]
        public async Task<IActionResult> GetStats(int id)
        {
            var stats = await _publisherRepo.GetPublisherStatsAsync(id);
            return Ok(stats);
        }
        [HttpGet("top-active")]
        public async Task<ActionResult<IEnumerable<PublisherDto>>> GetTopActivePublishers(
    [FromQuery] int count = 5,
    [FromQuery] DateTime? startDate = null,
    [FromQuery] DateTime? endDate = null)
        {
            var publishers = await _publisherRepo.GetTopActivePublishersAsync(
                count,
                startDate ?? DateTime.UtcNow.AddYears(-1),
                endDate ?? DateTime.UtcNow);

            return Ok(_mapper.Map<IEnumerable<PublisherDto>>(publishers));
        }
    }
}
