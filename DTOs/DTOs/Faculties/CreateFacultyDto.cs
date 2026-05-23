using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Faculties
{
    public class CreateFacultyDto
    {
        [Required(ErrorMessage = "Название факультета обязательно")]
        [MaxLength(200, ErrorMessage = "Название не более 200 символов")]
        public string Name { get; set; } = null!;

        [MaxLength(500, ErrorMessage = "Описание не более 500 символов")]
        public string? Description { get; set; }
    }
}