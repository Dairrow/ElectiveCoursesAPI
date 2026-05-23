using ElectiveCourses.DTOs.Schedules;
using ElectiveCourses.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectiveCourses.WebApi.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class SchedulesController : BaseApiController
    {
        private readonly IScheduleService _scheduleService;

        public SchedulesController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpGet("by-course/{courseId}")]
        [ProducesResponseType(typeof(IEnumerable<ScheduleDto>), 200)]
        public async Task<IActionResult> GetByCourseId(int courseId)
        {
            var schedules = await _scheduleService.GetByCourseIdAsync(courseId);
            return Ok(schedules);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ScheduleDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CreateScheduleDto dto)
        {
            var schedule = await _scheduleService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetByCourseId), new { courseId = schedule.CourseId }, schedule);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ScheduleDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateScheduleDto dto)
        {
            try
            {
                var updated = await _scheduleService.UpdateAsync(id, dto);
                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Элемент расписания с id {id} не найден");
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _scheduleService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Элемент расписания с id {id} не найден");
            }
        }
    }
}