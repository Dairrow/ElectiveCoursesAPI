using ElectiveCourses.DTOs.Common;
using ElectiveCourses.DTOs.Courses;
using ElectiveCourses.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectiveCourses.WebApi.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class CoursesController : BaseApiController
    {
        private readonly ICourseService _courseService;
        private readonly IFileStorageService _fileStorage;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(
            ICourseService courseService,
            IFileStorageService fileStorage,
            ILogger<CoursesController> logger)
        {
            _courseService = courseService;
            _fileStorage = fileStorage;
            _logger = logger;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CourseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null)
                return NotFound($"Курс с id {id} не найден");

            return Ok(course);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CourseListDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _courseService.GetAllAsync();
            return Ok(courses);
        }

        [HttpGet("paged")]
        [ProducesResponseType(typeof(PagedResponse<CourseListDto>), 200)]
        public async Task<IActionResult> GetPaged(
            [FromQuery] string? search,
            [FromQuery] string? sortBy = "title",
            [FromQuery] bool ascending = true,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? categoryId = null,
            [FromQuery] int? teacherId = null)
        {
            var (items, total) = await _courseService.GetPagedAsync(
                search, sortBy, ascending, page, pageSize, categoryId, teacherId);

            var response = new PagedResponse<CourseListDto>
            {
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Items = items
            };

            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CourseDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create(
            [FromForm] CreateCourseDto dto,
            IFormFile? imageFile,
            IFormFile? syllabusFile)
        {
            Data.Entities.CourseImage? image = null;
            if (imageFile != null)
            {
                image = await _fileStorage.CreateCourseImageAsync(imageFile);
                _logger.LogInformation("Изображение для курса сохранено: {Path}", image.StoredPath);
            }

            if (syllabusFile != null)
            {
                var syllabusPath = await _fileStorage.SaveFileAsync(syllabusFile, "uploads/syllabuses");
                dto.Syllabus = syllabusPath;
                _logger.LogInformation("Силлабус сохранён: {Path}", syllabusPath);
            }

            var result = await _courseService.CreateAsync(dto, image);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CourseDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] UpdateCourseDto dto,
            IFormFile? imageFile)
        {
            Data.Entities.CourseImage? image = null;
            if (imageFile != null)
            {
                image = await _fileStorage.CreateCourseImageAsync(imageFile);
                _logger.LogInformation("Новое изображение для курса {CourseId} сохранено", id);
            }

            try
            {
                var updated = await _courseService.UpdateAsync(id, dto, image);
                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Курс с id {id} не найден");
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _courseService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Курс с id {id} не найден");
            }
        }
    }
}