using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.DTOs.Schedules
{
    public class UpdateScheduleDto
    {
        [Required(ErrorMessage = "День недели обязателен")]
        [Range(0, 6)]
        public int DayOfWeek { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [MaxLength(50)]
        public string? Room { get; set; }
    }
}