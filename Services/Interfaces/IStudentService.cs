using ElectiveCourses.DTOs.Students;

namespace ElectiveCourses.Services.Interfaces
{
    public interface IStudentService
    {
        Task<StudentDto?> GetByIdAsync(int id);
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto> CreateAsync(CreateStudentDto dto);
        Task<StudentDto> UpdateAsync(int id, UpdateStudentDto dto);
        Task DeleteAsync(int id);
    }
}