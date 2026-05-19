using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.Data.Entities
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public int MaxStudents { get; set; }

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;

        public int CategoryId { get; set; }
        public CourseCategory Category { get; set; } = null!;

        [MaxLength(500)]
        public string? Syllabus { get; set; } 

        public int? ImageId { get; set; }
        public CourseImage? Image { get; set; }

        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}