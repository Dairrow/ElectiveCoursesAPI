namespace ElectiveCourses.DTOs.Students
{
    public class StudentDto
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public int FacultyId { get; set; }
        public string? FacultyName { get; set; }
        public string? Group { get; set; }
    }
}