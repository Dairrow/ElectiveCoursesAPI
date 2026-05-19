using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.Data.Entities
{
    public class Teacher
    {
        public int Id { get; set; }

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public int FacultyId { get; set; }
        public Faculty Faculty { get; set; } = null!;

        [MaxLength(100)]
        public string? AcademicDegree { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}