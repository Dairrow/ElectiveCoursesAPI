using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Enrollments
{
    public class CreateEnrollmentDto
    {
        [Required(ErrorMessage = "ID студента обязателен")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "ID курса обязателен")]
        public int CourseId { get; set; }
    }
}