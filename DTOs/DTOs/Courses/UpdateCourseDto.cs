using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Courses
{
    public class UpdateCourseDto
    {
        [Required(ErrorMessage = "Название курса обязательно")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Название должно содержать от 3 до 200 символов")]
        public string Title { get; set; } = null!;

        [MaxLength(2000, ErrorMessage = "Описание не может превышать 2000 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Укажите максимальное количество студентов")]
        [Range(1, 500, ErrorMessage = "Количество студентов должно быть от 1 до 500")]
        public int MaxStudents { get; set; }

        [Required(ErrorMessage = "Преподаватель обязателен")]
        public int TeacherId { get; set; }

        [Required(ErrorMessage = "Категория обязательна")]
        public int CategoryId { get; set; }

        public string? Syllabus { get; set; }
    }
}