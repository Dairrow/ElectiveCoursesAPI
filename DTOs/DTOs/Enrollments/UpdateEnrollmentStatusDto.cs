using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Enrollments
{
    public class UpdateEnrollmentStatusDto
    {
        [Required(ErrorMessage = "Статус обязателен")]
        [RegularExpression("^(Pending|Enrolled|Completed|Cancelled)$", ErrorMessage = "Недопустимый статус")]
        public string Status { get; set; } = null!;
    }
}