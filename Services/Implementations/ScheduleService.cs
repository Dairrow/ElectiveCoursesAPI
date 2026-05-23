using AutoMapper;
using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Schedules;
using ElectiveCourses.Repositories.Interfaces;
using ElectiveCourses.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Implementations
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ScheduleService> _logger;

        public ScheduleService(IScheduleRepository scheduleRepository, IMapper mapper, ILogger<ScheduleService> logger)
        {
            _scheduleRepository = scheduleRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<ScheduleDto>> GetByCourseIdAsync(int courseId)
        {
            var schedules = await _scheduleRepository.GetByCourseIdAsync(courseId);
            return _mapper.Map<IEnumerable<ScheduleDto>>(schedules);
        }

        public async Task<ScheduleDto> CreateAsync(CreateScheduleDto dto)
        {
            _logger.LogInformation("Добавление расписания для курса {CourseId}", dto.CourseId);
            var schedule = _mapper.Map<Schedule>(dto);
            await _scheduleRepository.AddAsync(schedule);
            await _scheduleRepository.SaveChangesAsync();
            _logger.LogInformation("Расписание создано с Id {ScheduleId}", schedule.Id);
            return _mapper.Map<ScheduleDto>(schedule);
        }

        public async Task<ScheduleDto> UpdateAsync(int id, UpdateScheduleDto dto)
        {
            var existing = await _scheduleRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Попытка обновления несуществующего расписания с Id {ScheduleId}", id);
                throw new KeyNotFoundException($"Расписание с идентификатором {id} не найдено");
            }

            _mapper.Map(dto, existing);
            _scheduleRepository.Update(existing);
            await _scheduleRepository.SaveChangesAsync();
            _logger.LogInformation("Расписание с Id {ScheduleId} обновлено", id);
            return _mapper.Map<ScheduleDto>(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var schedule = await _scheduleRepository.GetByIdAsync(id);
            if (schedule == null)
            {
                _logger.LogWarning("Попытка удаления несуществующего расписания с Id {ScheduleId}", id);
                throw new KeyNotFoundException($"Расписание с идентификатором {id} не найдено");
            }

            _scheduleRepository.Delete(schedule);
            await _scheduleRepository.SaveChangesAsync();
            _logger.LogInformation("Расписание с Id {ScheduleId} удалено", id);
        }
    }
}