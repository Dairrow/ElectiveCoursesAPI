using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Teachers
{
    public class CreateTeacherDto
    {
        [Required(ErrorMessage = "ID пользователя обязателен")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Факультет обязателен")]
        public int FacultyId { get; set; }

        [MaxLength(100, ErrorMessage = "Учёная степень не более 100 символов")]
        public string? AcademicDegree { get; set; }
    }
}