using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Students
{
    public class UpdateStudentDto
    {
        [Required(ErrorMessage = "Факультет обязателен")]
        public int FacultyId { get; set; }

        [MaxLength(50)]
        public string? Group { get; set; }
    }
}