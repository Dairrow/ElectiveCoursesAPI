using System.ComponentModel.DataAnnotations;

namespace ElectiveCourses.Data.Entities
{
    public class CourseImage
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string StoredPath { get; set; } = null!;

        [MaxLength(100)]
        public string? ContentType { get; set; }

        public long FileSize { get; set; }
    }
}