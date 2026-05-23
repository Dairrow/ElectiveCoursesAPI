using ElectiveCourses.DTOs.Faculties;

namespace ElectiveCourses.Services.Interfaces
{
    public interface IFacultyService
    {
        Task<FacultyDto?> GetByIdAsync(int id);
        Task<IEnumerable<FacultyDto>> GetAllAsync();
        Task<FacultyDto> CreateAsync(CreateFacultyDto dto);
        Task<FacultyDto> UpdateAsync(int id, UpdateFacultyDto dto);
        Task DeleteAsync(int id);
    }
}