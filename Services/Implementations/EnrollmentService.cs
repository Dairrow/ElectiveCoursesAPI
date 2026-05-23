using AutoMapper;
using ElectiveCourses.Data.Entities;
using ElectiveCourses.Data.Enums;
using ElectiveCourses.DTOs.Enrollments;
using ElectiveCourses.Repositories.Interfaces;
using ElectiveCourses.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Implementations
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<EnrollmentService> _logger;

        public EnrollmentService(IEnrollmentRepository enrollmentRepository, IMapper mapper, ILogger<EnrollmentService> logger)
        {
            _enrollmentRepository = enrollmentRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<EnrollmentDto?> GetByIdAsync(int id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (enrollment == null)
            {
                _logger.LogWarning("Запись о зачислении с Id {EnrollmentId} не найдена", id);
                return null;
            }
            return _mapper.Map<EnrollmentDto>(enrollment);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByStudentIdAsync(int studentId)
        {
            var enrollments = await _enrollmentRepository.GetByStudentIdAsync(studentId);
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByCourseIdAsync(int courseId)
        {
            var enrollments = await _enrollmentRepository.GetByCourseIdAsync(courseId);
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        }

        public async Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto dto)
        {
            _logger.LogInformation("Запись студента {StudentId} на курс {CourseId}", dto.StudentId, dto.CourseId);
            var enrollment = _mapper.Map<Enrollment>(dto);
            enrollment.EnrollmentDate = DateTime.UtcNow;
            enrollment.Status = EnrollmentStatus.Pending;

            await _enrollmentRepository.AddAsync(enrollment);
            await _enrollmentRepository.SaveChangesAsync();
            _logger.LogInformation("Запись о зачислении создана с Id {EnrollmentId}", enrollment.Id);
            return _mapper.Map<EnrollmentDto>(enrollment);
        }

        public async Task UpdateStatusAsync(int id, UpdateEnrollmentStatusDto dto)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (enrollment == null)
            {
                _logger.LogWarning("Запись о зачислении с Id {EnrollmentId} не найдена", id);
                throw new KeyNotFoundException($"Запись о зачислении с идентификатором {id} не найдена");
            }

            if (!Enum.TryParse<EnrollmentStatus>(dto.Status, out var newStatus))
            {
                throw new ArgumentException($"Недопустимый статус: {dto.Status}");
            }

            enrollment.Status = newStatus;
            _enrollmentRepository.Update(enrollment);
            await _enrollmentRepository.SaveChangesAsync();
            _logger.LogInformation("Статус зачисления {EnrollmentId} изменён на {Status}", id, dto.Status);
        }

        public async Task DeleteAsync(int id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (enrollment == null)
            {
                _logger.LogWarning("Попытка удаления несуществующей записи о зачислении с Id {EnrollmentId}", id);
                throw new KeyNotFoundException($"Запись о зачислении с идентификатором {id} не найдена");
            }

            _enrollmentRepository.Delete(enrollment);
            await _enrollmentRepository.SaveChangesAsync();
            _logger.LogInformation("Запись о зачислении с Id {EnrollmentId} удалена", id);
        }
    }
}