using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Categories
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Название категории обязательно")]
        [MaxLength(150, ErrorMessage = "Название не более 150 символов")]
        public string Name { get; set; } = null!;
    }
}