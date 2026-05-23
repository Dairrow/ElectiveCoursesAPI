namespace ElectiveCourses.DTOs.Courses
{
    public class CourseListDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int MaxStudents { get; set; }
        public string? TeacherName { get; set; }
        public string? CategoryName { get; set; }
        public string? ImageUrl { get; set; }
    }
}