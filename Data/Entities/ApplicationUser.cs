using Microsoft.AspNetCore.Identity;

namespace ElectiveCourses.Data.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string? FullName { get; set; }

        public Teacher? TeacherProfile { get; set; }
        public Student? StudentProfile { get; set; }
    }
}