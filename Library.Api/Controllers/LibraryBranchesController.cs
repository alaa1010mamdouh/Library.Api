using AutoMapper;
using Library.Api.Dto;
using Library.Core.Entities;
using Library.Core.Entities.Dto;
using Library.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Library.Api.Controllers
{
   
    public class LibraryBranchesController :ApiBaseController
    {

        



        private readonly IGenericRepository<LibraryBranch> _genericRepo;
        private readonly ILibraryBranchRepository _branchRepo;
        private readonly IMapper _mapper;
        private readonly ILogger<LibraryBranchesController> _logger;

        public LibraryBranchesController(
            IGenericRepository<LibraryBranch> genericRepo,
            ILibraryBranchRepository branchRepo,
            IMapper mapper,
            ILogger<LibraryBranchesController> logger)
        {
            _genericRepo = genericRepo;
            _branchRepo = branchRepo;
            _mapper = mapper;
            _logger = logger;
        }


   

        /// <summary>
        /// الحصول على فرع معين بالتفاصيل الكاملة
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(LibraryBranchDetailsDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var branch = await _genericRepo.GetByIdAsync(id);
                if (branch == null) return NotFound();

                return Ok(_mapper.Map<LibraryBranchDetailsDto>(branch));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching branch with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// الحصول على فرع مع موظفيه
        /// </summary>
        [HttpGet("{id}/with-staff")]
        [ProducesResponseType(typeof(BranchWithStaffDto), 200)]
        public async Task<IActionResult> GetWithStaff(int id)
        {
            try
            {
                var branch = await _branchRepo.GetBranchWithStaffAsync(id);
                if (branch == null) return NotFound();

                return Ok(_mapper.Map<BranchWithStaffDto>(branch));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching branch staff with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// إضافة فرع جديد
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(LibraryBranchDto), 201)]
        public async Task<IActionResult> Create([FromBody] CreateLibraryBranchDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var branch = _mapper.Map<LibraryBranch>(dto);
                await _genericRepo.AddAsync(branch);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = branch.Id },
                    _mapper.Map<LibraryBranchDto>(branch));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating new branch");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// تحديث بيانات فرع
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLibraryBranchDto dto)
        {
            try
            {
                if (id != dto.Id)
                    return BadRequest("ID mismatch");

                var branch = await _genericRepo.GetByIdAsync(id);
                if (branch == null) return NotFound();

                _mapper.Map(dto, branch);
                await _genericRepo.UpdateAsync(branch);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating branch with id {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// الحصول على إحصاءات الفرع
        /// </summary>
        [HttpGet("{id}/stats")]
        [ProducesResponseType(typeof(Dto.LibraryBranchStatsDto), 200)]
        public async Task<IActionResult> GetStats(int id)
        {
            try
            {
                var stats = await _branchRepo.GetBranchStatsAsync(id);
                if (stats == null) return NotFound();

                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching stats for branch {id}");
                return StatusCode(500, "Internal server error");
            }
        }

    }
}
