using AutoMapper;
using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Faculties;
using ElectiveCourses.Repositories.Interfaces;
using ElectiveCourses.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Implementations
{
    public class FacultyService : IFacultyService
    {
        private readonly IFacultyRepository _facultyRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<FacultyService> _logger;

        public FacultyService(IFacultyRepository facultyRepository, IMapper mapper, ILogger<FacultyService> logger)
        {
            _facultyRepository = facultyRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<FacultyDto?> GetByIdAsync(int id)
        {
            var faculty = await _facultyRepository.GetByIdAsync(id);
            if (faculty == null)
            {
                _logger.LogWarning("Факультет с Id {FacultyId} не найден", id);
                return null;
            }
            return _mapper.Map<FacultyDto>(faculty);
        }

        public async Task<IEnumerable<FacultyDto>> GetAllAsync()
        {
            var faculties = await _facultyRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<FacultyDto>>(faculties);
        }

        public async Task<FacultyDto> CreateAsync(CreateFacultyDto dto)
        {
            _logger.LogInformation("Создание факультета: {Name}", dto.Name);
            var faculty = _mapper.Map<Faculty>(dto);
            await _facultyRepository.AddAsync(faculty);
            await _facultyRepository.SaveChangesAsync();
            _logger.LogInformation("Факультет создан с Id {FacultyId}", faculty.Id);
            return _mapper.Map<FacultyDto>(faculty);
        }

        public async Task<FacultyDto> UpdateAsync(int id, UpdateFacultyDto dto)
        {
            var existing = await _facultyRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Попытка обновления несуществующего факультета с Id {FacultyId}", id);
                throw new KeyNotFoundException($"Факультет с идентификатором {id} не найден");
            }

            _mapper.Map(dto, existing);
            _facultyRepository.Update(existing);
            await _facultyRepository.SaveChangesAsync();
            _logger.LogInformation("Факультет с Id {FacultyId} обновлён", id);
            return _mapper.Map<FacultyDto>(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var faculty = await _facultyRepository.GetByIdAsync(id);
            if (faculty == null)
            {
                _logger.LogWarning("Попытка удаления несуществующего факультета с Id {FacultyId}", id);
                throw new KeyNotFoundException($"Факультет с идентификатором {id} не найден");
            }

            _facultyRepository.Delete(faculty);
            await _facultyRepository.SaveChangesAsync();
            _logger.LogInformation("Факультет с Id {FacultyId} удалён", id);
        }
    }
}