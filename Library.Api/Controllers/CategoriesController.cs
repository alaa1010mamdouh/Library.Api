using AutoMapper;
using Library.Api.Dto;
using Library.Core;
using Library.Core.Entities;
using Library.Core.interfaces;
using Library.Repository.RepoImplement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Library.Api.Controllers
{

    public class CategoriesController : ApiBaseController
    {
        private readonly IGenericRepository<Category> _genericRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(
            IGenericRepository<Category> genericRepo,
            ICategoryRepository categoryRepo,
            IMapper mapper,
            ILogger<CategoriesController> logger)
        {
            _genericRepo = genericRepo;
            _categoryRepo = categoryRepo;
            _mapper = mapper;
            _logger = logger;
        }

   

        [HttpGet("{id}/with-books")]
        [ProducesResponseType(typeof(CategoryWithBooksDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetWithBooks(int id)
        {
            var category = await _categoryRepo.GetCategoryWithBooksAsync(id);
            if (category == null) return NotFound();

            return Ok(_mapper.Map<CategoryWithBooksDto>(category));
        }
       


        [HttpGet("top/{count}")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetTopCategories(
    int count = 5,
    [FromQuery] DateTime? startDate = null,
    [FromQuery] DateTime? endDate = null)
        {
            var categories = await _categoryRepo.GetTopCategoriesAsync(
                count,
                startDate ?? DateTime.MinValue,
                endDate ?? DateTime.MaxValue);

            return Ok(_mapper.Map<IEnumerable<CategoryDto>>(categories));
        }
    }
}
