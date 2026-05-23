using ElectiveCourses.DTOs.Teachers;

namespace ElectiveCourses.Services.Interfaces
{
    public interface ITeacherService
    {
        Task<TeacherDto?> GetByIdAsync(int id);
        Task<IEnumerable<TeacherDto>> GetAllAsync();
        Task<TeacherDto> CreateAsync(CreateTeacherDto dto);
        Task<TeacherDto> UpdateAsync(int id, UpdateTeacherDto dto);
        Task DeleteAsync(int id);
    }
}