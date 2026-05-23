using AutoMapper;
using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Students;
using ElectiveCourses.Repositories.Interfaces;
using ElectiveCourses.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository studentRepository, IMapper mapper, ILogger<StudentService> logger)
        {
            _studentRepository = studentRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Студент с Id {StudentId} не найден", id);
                return null;
            }
            return _mapper.Map<StudentDto>(student);
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var students = await _studentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
        {
            _logger.LogInformation("Создание студента с UserId {UserId}", dto.UserId);
            var student = _mapper.Map<Student>(dto);
            await _studentRepository.AddAsync(student);
            await _studentRepository.SaveChangesAsync();
            _logger.LogInformation("Студент создан с Id {StudentId}", student.Id);
            return _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto> UpdateAsync(int id, UpdateStudentDto dto)
        {
            var existing = await _studentRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Попытка обновления несуществующего студента с Id {StudentId}", id);
                throw new KeyNotFoundException($"Студент с идентификатором {id} не найден");
            }

            _mapper.Map(dto, existing);
            _studentRepository.Update(existing);
            await _studentRepository.SaveChangesAsync();
            _logger.LogInformation("Студент с Id {StudentId} обновлён", id);
            return _mapper.Map<StudentDto>(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Попытка удаления несуществующего студента с Id {StudentId}", id);
                throw new KeyNotFoundException($"Студент с идентификатором {id} не найден");
            }

            _studentRepository.Delete(student);
            await _studentRepository.SaveChangesAsync();
            _logger.LogInformation("Студент с Id {StudentId} удалён", id);
        }
    }
}