using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Courses;

namespace ElectiveCourses.Services.Interfaces
{
    public interface ICourseService
    {
        Task<CourseDto?> GetByIdAsync(int id);
        Task<IEnumerable<CourseListDto>> GetAllAsync();
        Task<(IEnumerable<CourseListDto> courses, int total)> GetPagedAsync(
            string? search, string? sortBy, bool ascending, int page, int pageSize,
            int? categoryId, int? teacherId);
        Task<CourseDto> CreateAsync(CreateCourseDto dto, CourseImage? image = null);
        Task<CourseDto> UpdateAsync(int id, UpdateCourseDto dto, CourseImage? image = null);
        Task DeleteAsync(int id);
    }
}