using ElectiveCourses.DTOs.Enrollments;

namespace ElectiveCourses.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto?> GetByIdAsync(int id);
        Task<IEnumerable<EnrollmentDto>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<EnrollmentDto>> GetByCourseIdAsync(int courseId);
        Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto dto);
        Task UpdateStatusAsync(int id, UpdateEnrollmentStatusDto dto);
        Task DeleteAsync(int id);
    }
}