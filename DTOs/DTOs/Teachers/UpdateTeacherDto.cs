using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Teachers
{
    public class UpdateTeacherDto
    {
        [Required(ErrorMessage = "Факультет обязателен")]
        public int FacultyId { get; set; }

        [MaxLength(100)]
        public string? AcademicDegree { get; set; }
    }
}