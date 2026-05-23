using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Schedules
{
    public class CreateScheduleDto
    {
        [Required(ErrorMessage = "ID курса обязателен")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "День недели обязателен")]
        [Range(0, 6, ErrorMessage = "День недели от 0 до 6")]
        public int DayOfWeek { get; set; }

        [Required(ErrorMessage = "Время начала обязательно")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "Время окончания обязательно")]
        public TimeSpan EndTime { get; set; }

        [MaxLength(50, ErrorMessage = "Аудитория не более 50 символов")]
        public string? Room { get; set; }
    }
}