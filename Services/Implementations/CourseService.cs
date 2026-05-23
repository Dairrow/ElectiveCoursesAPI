using AutoMapper;
using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Courses;
using ElectiveCourses.Repositories.Interfaces;
using ElectiveCourses.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ICourseImageRepository _courseImageRepository;
        private readonly IFileStorageService _fileStorage;
        private readonly IMapper _mapper;
        private readonly ILogger<CourseService> _logger;

        public CourseService(
            ICourseRepository courseRepository,
            ICourseImageRepository courseImageRepository,
            IFileStorageService fileStorage,
            IMapper mapper,
            ILogger<CourseService> logger)
        {
            _courseRepository = courseRepository;
            _courseImageRepository = courseImageRepository;
            _fileStorage = fileStorage;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null) return null;
            return _mapper.Map<CourseDto>(course);
        }

        public async Task<IEnumerable<CourseListDto>> GetAllAsync()
        {
            var courses = await _courseRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CourseListDto>>(courses);
        }

        public async Task<(IEnumerable<CourseListDto> courses, int total)> GetPagedAsync(
            string? search, string? sortBy, bool ascending, int page, int pageSize,
            int? categoryId, int? teacherId)
        {
            var (entities, total) = await _courseRepository.GetPagedAsync(
                search, sortBy, ascending, page, pageSize, categoryId, teacherId);
            return (_mapper.Map<IEnumerable<CourseListDto>>(entities), total);
        }

        public async Task<CourseDto> CreateAsync(CreateCourseDto dto, CourseImage? image = null)
        {
            _logger.LogInformation("Создание курса: {Title}", dto.Title);
            var course = _mapper.Map<Course>(dto);
            if (image != null)
                course.Image = image;

            await _courseRepository.AddAsync(course);
            await _courseRepository.SaveChangesAsync();
            _logger.LogInformation("Курс создан с Id {CourseId}", course.Id);
            return _mapper.Map<CourseDto>(course);
        }

        public async Task<CourseDto> UpdateAsync(int id, UpdateCourseDto dto, CourseImage? image = null)
        {
            var existing = await _courseRepository.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Курс с id {id} не найден");

            _mapper.Map(dto, existing);

            if (image != null)
            {
                if (existing.Image != null)
                {
                    _fileStorage.DeleteFile(existing.Image.StoredPath);
                    _courseImageRepository.Delete(existing.Image);
                }
                existing.Image = image;
            }

            _courseRepository.Update(existing);
            await _courseRepository.SaveChangesAsync();
            _logger.LogInformation("Курс {CourseId} обновлён", id);
            return _mapper.Map<CourseDto>(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null)
                throw new KeyNotFoundException($"Курс с id {id} не найден");

            if (course.Image != null)
            {
                _fileStorage.DeleteFile(course.Image.StoredPath);
                _courseImageRepository.Delete(course.Image);
            }
            if (!string.IsNullOrEmpty(course.Syllabus))
            {
                _fileStorage.DeleteFile(course.Syllabus);
            }

            _courseRepository.Delete(course);
            await _courseRepository.SaveChangesAsync();
            _logger.LogInformation("Курс {CourseId} удалён", id);
        }
    }
}