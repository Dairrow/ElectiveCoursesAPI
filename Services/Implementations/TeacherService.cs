using AutoMapper;
using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Teachers;
using ElectiveCourses.Repositories.Interfaces;
using ElectiveCourses.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Implementations
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<TeacherService> _logger;

        public TeacherService(ITeacherRepository teacherRepository, IMapper mapper, ILogger<TeacherService> logger)
        {
            _teacherRepository = teacherRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<TeacherDto?> GetByIdAsync(int id)
        {
            var teacher = await _teacherRepository.GetByIdAsync(id);
            return teacher == null ? null : _mapper.Map<TeacherDto>(teacher);
        }

        public async Task<IEnumerable<TeacherDto>> GetAllAsync()
        {
            var teachers = await _teacherRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<TeacherDto>>(teachers);
        }

        public async Task<TeacherDto> CreateAsync(CreateTeacherDto dto)
        {
            var teacher = _mapper.Map<Teacher>(dto);
            await _teacherRepository.AddAsync(teacher);
            await _teacherRepository.SaveChangesAsync();
            _logger.LogInformation("Создан преподаватель с UserId {UserId}", dto.UserId);
            return _mapper.Map<TeacherDto>(teacher);
        }

        public async Task<TeacherDto> UpdateAsync(int id, UpdateTeacherDto dto)
        {
            var teacher = await _teacherRepository.GetByIdAsync(id);
            if (teacher == null)
                throw new KeyNotFoundException($"Преподаватель с id {id} не найден");
            _mapper.Map(dto, teacher);
            _teacherRepository.Update(teacher);
            await _teacherRepository.SaveChangesAsync();
            return _mapper.Map<TeacherDto>(teacher);
        }

        public async Task DeleteAsync(int id)
        {
            var teacher = await _teacherRepository.GetByIdAsync(id);
            if (teacher == null)
                throw new KeyNotFoundException($"Преподаватель с id {id} не найден");
            _teacherRepository.Delete(teacher);
            await _teacherRepository.SaveChangesAsync();
        }
    }
}