using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Categories
{
    public class UpdateCategoryDto
    {
        [Required(ErrorMessage = "Название категории обязательно")]
        [MaxLength(150)]
        public string Name { get; set; } = null!;
    }
}