using AutoMapper;
using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Courses;
using ElectiveCourses.Repositories.Interfaces;
using ElectiveCourses.Services.Implementations;
using ElectiveCourses.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using FluentAssertions;

namespace ElectiveCourses.UnitTests.Services
{
    public class CourseServiceTests
    {
        private readonly Mock<ICourseRepository> _mockCourseRepo;
        private readonly Mock<ICourseImageRepository> _mockImageRepo;
        private readonly Mock<IFileStorageService> _mockFileStorage;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<CourseService>> _mockLogger;
        private readonly CourseService _service;

        public CourseServiceTests()
        {
            _mockCourseRepo = new Mock<ICourseRepository>();
            _mockImageRepo = new Mock<ICourseImageRepository>();
            _mockFileStorage = new Mock<IFileStorageService>();
            _mockLogger = new Mock<ILogger<CourseService>>();

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ElectiveCourses.Services.Mapping.MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            _service = new CourseService(
                _mockCourseRepo.Object,
                _mockImageRepo.Object,
                _mockFileStorage.Object,
                _mapper,
                _mockLogger.Object
            );
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsCourseDto()
        {
            var course = new Course
            {
                Id = 1,
                Title = "Test",
                MaxStudents = 10,
                TeacherId = 1,
                CategoryId = 1,
                Teacher = new Teacher { User = new ApplicationUser { FullName = "Преподаватель" } },
                Category = new CourseCategory { Name = "Категория" }
            };
            _mockCourseRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(course);

            var result = await _service.GetByIdAsync(1);

            result.Should().NotBeNull();
            result!.Title.Should().Be("Test");
            result.TeacherName.Should().Be("Преподаватель");
            result.CategoryName.Should().Be("Категория");
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            _mockCourseRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);

            var result = await _service.GetByIdAsync(99);

            result.Should().BeNull();
        }

        [Fact]
        public async Task CreateAsync_ValidDto_ReturnsCreatedCourse()
        {
            var createDto = new CreateCourseDto
            {
                Title = "New Course",
                MaxStudents = 15,
                TeacherId = 2,
                CategoryId = 2
            };
            _mockCourseRepo.Setup(r => r.AddAsync(It.IsAny<Course>()))
                           .Callback<Course>(c => c.Id = 5);

            var result = await _service.CreateAsync(createDto);

            result.Id.Should().Be(5);
            result.Title.Should().Be("New Course");
            _mockCourseRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ExistingCourse_UpdatesData()
        {
            var existing = new Course
            {
                Id = 1,
                Title = "Old",
                TeacherId = 1,
                CategoryId = 1,
                MaxStudents = 10,
                Teacher = new Teacher { User = new ApplicationUser { FullName = "Teacher" } },
                Category = new CourseCategory { Name = "Cat" }
            };
            _mockCourseRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            var updateDto = new UpdateCourseDto
            {
                Title = "Updated",
                MaxStudents = 20,
                TeacherId = 1,
                CategoryId = 1
            };

            var result = await _service.UpdateAsync(1, updateDto);

            result.Title.Should().Be("Updated");
            result.MaxStudents.Should().Be(20);
            _mockCourseRepo.Verify(r => r.Update(existing), Times.Once);
            _mockCourseRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_NonExisting_ThrowsKeyNotFoundException()
        {
            _mockCourseRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);
            Func<Task> act = async () => await _service.UpdateAsync(99, new UpdateCourseDto
            {
                Title = "X",
                MaxStudents = 10,
                TeacherId = 1,
                CategoryId = 1
            });

            await act.Should().ThrowAsync<KeyNotFoundException>();
        }

        [Fact]
        public async Task DeleteAsync_ExistingCourse_RemovesCourseAndFiles()
        {
            var existing = new Course
            {
                Id = 1,
                Title = "ToDelete",
                Image = new CourseImage { Id = 1, StoredPath = "/uploads/test.jpg" },
                Syllabus = "/uploads/syllabi/test.pdf"
            };
            _mockCourseRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

            await _service.DeleteAsync(1);

            _mockFileStorage.Verify(f => f.DeleteFile("/uploads/test.jpg"), Times.Once);
            _mockFileStorage.Verify(f => f.DeleteFile("/uploads/syllabi/test.pdf"), Times.Once);
            _mockImageRepo.Verify(i => i.Delete(existing.Image), Times.Once);
            _mockCourseRepo.Verify(r => r.Delete(existing), Times.Once);
            _mockCourseRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_NonExisting_ThrowsKeyNotFoundException()
        {
            _mockCourseRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);
            Func<Task> act = async () => await _service.DeleteAsync(99);

            await act.Should().ThrowAsync<KeyNotFoundException>();
        }
    }
}