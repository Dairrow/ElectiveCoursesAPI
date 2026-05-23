using ElectiveCourses.DTOs.Faculties;
using ElectiveCourses.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectiveCourses.WebApi.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class FacultiesController : BaseApiController
    {
        private readonly IFacultyService _facultyService;

        public FacultiesController(IFacultyService facultyService)
        {
            _facultyService = facultyService;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(FacultyDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var faculty = await _facultyService.GetByIdAsync(id);
            if (faculty == null)
                return NotFound($"Факультет с id {id} не найден");
            return Ok(faculty);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<FacultyDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var faculties = await _facultyService.GetAllAsync();
            return Ok(faculties);
        }

        [HttpPost]
        [ProducesResponseType(typeof(FacultyDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CreateFacultyDto dto)
        {
            var faculty = await _facultyService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = faculty.Id }, faculty);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(FacultyDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateFacultyDto dto)
        {
            try
            {
                var updated = await _facultyService.UpdateAsync(id, dto);
                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Факультет с id {id} не найден");
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _facultyService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Факультет с id {id} не найден");
            }
        }
    }
}