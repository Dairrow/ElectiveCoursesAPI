using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.Data.Entities
{
    public class CourseCategory
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = null!;

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}