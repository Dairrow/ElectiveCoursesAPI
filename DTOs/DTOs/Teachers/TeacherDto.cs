namespace ElectiveCourses.DTOs.Teachers
{
    public class TeacherDto
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public int FacultyId { get; set; }
        public string? FacultyName { get; set; }
        public string? AcademicDegree { get; set; }
    }
}