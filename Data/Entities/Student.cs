using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.Data.Entities
{
    public class Student
    {
        public int Id { get; set; }

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public int FacultyId { get; set; }
        public Faculty Faculty { get; set; } = null!;

        [MaxLength(50)]
        public string? Group { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}