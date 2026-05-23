using AutoMapper;
using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Categories;
using ElectiveCourses.Repositories.Interfaces;
using ElectiveCourses.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICourseCategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ICourseCategoryRepository categoryRepository, IMapper mapper, ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                _logger.LogWarning("Категория с Id {CategoryId} не найдена", id);
                return null;
            }
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            _logger.LogInformation("Создание категории: {Name}", dto.Name);
            var category = _mapper.Map<CourseCategory>(dto);
            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();
            _logger.LogInformation("Категория создана с Id {CategoryId}", category.Id);
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var existing = await _categoryRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Попытка обновления несуществующей категории с Id {CategoryId}", id);
                throw new KeyNotFoundException($"Категория с идентификатором {id} не найдена");
            }

            _mapper.Map(dto, existing);
            _categoryRepository.Update(existing);
            await _categoryRepository.SaveChangesAsync();
            _logger.LogInformation("Категория с Id {CategoryId} обновлена", id);
            return _mapper.Map<CategoryDto>(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                _logger.LogWarning("Попытка удаления несуществующей категории с Id {CategoryId}", id);
                throw new KeyNotFoundException($"Категория с идентификатором {id} не найдена");
            }

            _categoryRepository.Delete(category);
            await _categoryRepository.SaveChangesAsync();
            _logger.LogInformation("Категория с Id {CategoryId} удалена", id);
        }
    }
}