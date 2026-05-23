using ElectiveCourses.DTOs.Schedules;

namespace ElectiveCourses.Services.Interfaces
{
    public interface IScheduleService
    {
        Task<IEnumerable<ScheduleDto>> GetByCourseIdAsync(int courseId);
        Task<ScheduleDto> CreateAsync(CreateScheduleDto dto);
        Task<ScheduleDto> UpdateAsync(int id, UpdateScheduleDto dto);
        Task DeleteAsync(int id);
    }
}