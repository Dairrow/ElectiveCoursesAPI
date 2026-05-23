using ElectiveCourses.Data.Entities;
using Microsoft.AspNetCore.Http;

namespace ElectiveCourses.Services.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string folder = "uploads");

        void DeleteFile(string? relativePath);

        Task<CourseImage> CreateCourseImageAsync(IFormFile file);
    }
}