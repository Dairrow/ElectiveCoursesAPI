using ElectiveCourses.Data.Enums;

namespace ElectiveCourses.Data.Entities
{
    public class Enrollment
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public DateTime EnrollmentDate { get; set; }

        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;
    }
}