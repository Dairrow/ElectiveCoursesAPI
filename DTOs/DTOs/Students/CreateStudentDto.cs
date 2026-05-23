using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Students
{
    public class CreateStudentDto
    {
        [Required(ErrorMessage = "ID пользователя обязателен")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Факультет обязателен")]
        public int FacultyId { get; set; }

        [MaxLength(50, ErrorMessage = "Группа не более 50 символов")]
        public string? Group { get; set; }
    }
}