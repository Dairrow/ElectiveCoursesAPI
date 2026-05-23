using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Faculties
{
    public class UpdateFacultyDto
    {
        [Required(ErrorMessage = "Название факультета обязательно")]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}