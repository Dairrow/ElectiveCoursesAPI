using ElectiveCourses.Data.Entities;
using ElectiveCourses.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Implementations
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FileStorageService> _logger;

        public FileStorageService(IWebHostEnvironment environment, ILogger<FileStorageService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folder = "uploads")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Файл не предоставлен или пуст");

            var webRoot = _environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");
                Directory.CreateDirectory(webRoot);
            }

            var uploadsFolder = Path.Combine(webRoot, folder);
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = $"/{folder}/{uniqueFileName}";
            _logger.LogInformation("Файл сохранён: {RelativePath}", relativePath);
            return relativePath;
        }

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            var webRoot = _environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
                webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");

            var fullPath = Path.Combine(webRoot, relativePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                _logger.LogInformation("Файл удалён: {FullPath}", fullPath);
            }
        }

        public async Task<CourseImage> CreateCourseImageAsync(IFormFile file)
        {
            var relativePath = await SaveFileAsync(file, "uploads/courses");
            var image = new CourseImage
            {
                FileName = file.FileName,
                StoredPath = relativePath,
                ContentType = file.ContentType,
                FileSize = file.Length
            };
            return image;
        }
    }
}