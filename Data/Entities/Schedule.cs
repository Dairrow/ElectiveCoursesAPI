using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.Data.Entities
{
    public class Schedule
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        [MaxLength(50)]
        public string? Room { get; set; }
    }
}