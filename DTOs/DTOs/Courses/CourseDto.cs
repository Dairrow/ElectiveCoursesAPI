namespace ElectiveCourses.DTOs.Courses
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int MaxStudents { get; set; }
        public int TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? ImageUrl { get; set; }
        public string? Syllabus { get; set; }
    }
}