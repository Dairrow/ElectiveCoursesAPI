using ElectiveCourses.Data.Entities;
using ElectiveCourses.Data.Enums;
using ElectiveCourses.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ElectiveCourses.Services.Helpers
{
    public class DataSeeder
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IFacultyRepository _facultyRepo;
        private readonly ITeacherRepository _teacherRepo;
        private readonly IStudentRepository _studentRepo;
        private readonly ICourseCategoryRepository _categoryRepo;
        private readonly ICourseRepository _courseRepo;
        private readonly IScheduleRepository _scheduleRepo;
        private readonly IEnrollmentRepository _enrollmentRepo;
        private readonly ILogger<DataSeeder> _logger;

        public DataSeeder(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IFacultyRepository facultyRepo,
            ITeacherRepository teacherRepo,
            IStudentRepository studentRepo,
            ICourseCategoryRepository categoryRepo,
            ICourseRepository courseRepo,
            IScheduleRepository scheduleRepo,
            IEnrollmentRepository enrollmentRepo,
            ILogger<DataSeeder> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _facultyRepo = facultyRepo;
            _teacherRepo = teacherRepo;
            _studentRepo = studentRepo;
            _categoryRepo = categoryRepo;
            _courseRepo = courseRepo;
            _scheduleRepo = scheduleRepo;
            _enrollmentRepo = enrollmentRepo;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            _logger.LogInformation("Начат сидинг тестовых данных");

            await SeedRolesAsync();
            await SeedFacultiesAsync();
            await SeedCategoriesAsync();
            await SeedUsersAndProfilesAsync();
            await SeedCoursesAsync();
            await SeedSchedulesAsync();
            await SeedEnrollmentsAsync();

            _logger.LogInformation("Сидинг тестовых данных завершён");
        }

        private async Task SeedRolesAsync()
        {
            string[] roles = { "Admin", "Teacher", "Student" };
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new ApplicationRole { Name = role });
                    _logger.LogInformation("Создана роль {Role}", role);
                }
            }
        }

        private async Task SeedFacultiesAsync()
        {
            var all = await _facultyRepo.GetAllAsync();
            if (all.Any()) return;

            var faculties = new List<Faculty>
            {
                new Faculty { Name = "Факультет информационных технологий", Description = "ИТ" },
                new Faculty { Name = "Экономический факультет", Description = "Эконом" },
                new Faculty { Name = "Гуманитарный факультет", Description = "Гум" }
            };
            foreach (var f in faculties)
                await _facultyRepo.AddAsync(f);
            await _facultyRepo.SaveChangesAsync();
            _logger.LogInformation("Добавлены факультеты");
        }

        private async Task SeedCategoriesAsync()
        {
            var all = await _categoryRepo.GetAllAsync();
            if (all.Any()) return;

            var categories = new List<CourseCategory>
            {
                new CourseCategory { Name = "Программирование" },
                new CourseCategory { Name = "Дизайн" },
                new CourseCategory { Name = "Менеджмент" },
                new CourseCategory { Name = "Математика" }
            };
            foreach (var c in categories)
                await _categoryRepo.AddAsync(c);
            await _categoryRepo.SaveChangesAsync();
            _logger.LogInformation("Добавлены категории");
        }

        private async Task SeedUsersAndProfilesAsync()
        {
            var adminEmail = "admin@courses.com";
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    FullName = "Администратор Системы"
                };
                await _userManager.CreateAsync(adminUser, "Admin123!");
                await _userManager.AddToRoleAsync(adminUser, "Admin");
                _logger.LogInformation("Администратор создан");
            }

            var teacherEmails = new[] { "ivanov@university.com", "petrova@university.com" };
            var teacherNames = new[] { "Иванов Иван Иванович", "Петрова Анна Сергеевна" };
            var faculties = (await _facultyRepo.GetAllAsync()).ToList();

            for (int i = 0; i < teacherEmails.Length; i++)
            {
                var user = await _userManager.FindByEmailAsync(teacherEmails[i]);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = teacherEmails[i].Split('@')[0],
                        Email = teacherEmails[i],
                        FullName = teacherNames[i]
                    };
                    await _userManager.CreateAsync(user, "Teacher123!");
                    await _userManager.AddToRoleAsync(user, "Teacher");
                }

                var existingTeacher = (await _teacherRepo.GetAllAsync())
                    .FirstOrDefault(t => t.UserId == user.Id);
                if (existingTeacher == null)
                {
                    var teacher = new Teacher
                    {
                        UserId = user.Id,
                        FacultyId = faculties[i % faculties.Count].Id,
                        AcademicDegree = i == 0 ? "Кандидат технических наук" : "Доктор экономических наук"
                    };
                    await _teacherRepo.AddAsync(teacher);
                }
            }
            await _teacherRepo.SaveChangesAsync();
            _logger.LogInformation("Преподаватели созданы");

            var studentEmails = new[] { "student1@university.com", "student2@university.com", "student3@university.com" };
            var studentNames = new[] { "Сидоров Алексей", "Кузнецова Мария", "Морозов Дмитрий" };
            for (int i = 0; i < studentEmails.Length; i++)
            {
                var user = await _userManager.FindByEmailAsync(studentEmails[i]);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = studentEmails[i].Split('@')[0],
                        Email = studentEmails[i],
                        FullName = studentNames[i]
                    };
                    await _userManager.CreateAsync(user, "Student123!");
                    await _userManager.AddToRoleAsync(user, "Student");
                }

                var existingStudent = (await _studentRepo.GetAllAsync())
                    .FirstOrDefault(s => s.UserId == user.Id);
                if (existingStudent == null)
                {
                    var student = new Student
                    {
                        UserId = user.Id,
                        FacultyId = faculties[i % faculties.Count].Id,
                        Group = $"Б20-{100 + i}"
                    };
                    await _studentRepo.AddAsync(student);
                }
            }
            await _studentRepo.SaveChangesAsync();
            _logger.LogInformation("Студенты созданы");
        }

        private async Task SeedCoursesAsync()
        {
            var existing = await _courseRepo.GetAllAsync();
            if (existing.Any()) return;

            var teachers = (await _teacherRepo.GetAllAsync()).ToList();
            var categories = (await _categoryRepo.GetAllAsync()).ToList();

            var courses = new List<Course>
            {
                new Course
                {
                    Title = "Основы C# и .NET",
                    Description = "Факультатив по разработке на платформе .NET",
                    MaxStudents = 25,
                    TeacherId = teachers[0].Id,
                    CategoryId = categories.First(c => c.Name == "Программирование").Id,
                    Syllabus = "/uploads/syllabuses/csharp_basics.pdf"
                },
                new Course
                {
                    Title = "Веб-дизайн для начинающих",
                    Description = "Основы UX/UI и работа с Figma",
                    MaxStudents = 20,
                    TeacherId = teachers[1].Id,
                    CategoryId = categories.First(c => c.Name == "Дизайн").Id
                },
                new Course
                {
                    Title = "Управление проектами",
                    Description = "Agile, Scrum, Kanban",
                    MaxStudents = 30,
                    TeacherId = teachers[0].Id,
                    CategoryId = categories.First(c => c.Name == "Менеджмент").Id
                }
            };

            foreach (var c in courses)
                await _courseRepo.AddAsync(c);
            await _courseRepo.SaveChangesAsync();
            _logger.LogInformation("Курсы созданы");
        }

        private async Task SeedSchedulesAsync()
        {
            var existing = await _scheduleRepo.GetAllAsync();
            if (existing.Any()) return;

            var courses = (await _courseRepo.GetAllAsync()).ToList();
            if (!courses.Any()) return;

            var schedules = new List<Schedule>
            {
                new Schedule
                {
                    CourseId = courses[0].Id,
                    DayOfWeek = 1,
                    StartTime = new TimeSpan(10, 0, 0),
                    EndTime = new TimeSpan(11, 30, 0),
                    Room = "312"
                },
                new Schedule
                {
                    CourseId = courses[1].Id,
                    DayOfWeek = 3,
                    StartTime = new TimeSpan(14, 0, 0),
                    EndTime = new TimeSpan(15, 30, 0),
                    Room = "205"
                }
            };

            foreach (var s in schedules)
                await _scheduleRepo.AddAsync(s);
            await _scheduleRepo.SaveChangesAsync();
            _logger.LogInformation("Расписания созданы");
        }

        private async Task SeedEnrollmentsAsync()
        {
            var existing = await _enrollmentRepo.GetAllAsync();
            if (existing.Any()) return;

            var students = (await _studentRepo.GetAllAsync()).ToList();
            var courses = (await _courseRepo.GetAllAsync()).ToList();
            if (!students.Any() || !courses.Any()) return;

            var enrollments = new List<Enrollment>
            {
                new Enrollment
                {
                    StudentId = students[0].Id,
                    CourseId = courses[0].Id,
                    EnrollmentDate = DateTime.UtcNow,
                    Status = EnrollmentStatus.Enrolled
                },
                new Enrollment
                {
                    StudentId = students[1].Id,
                    CourseId = courses[0].Id,
                    EnrollmentDate = DateTime.UtcNow,
                    Status = EnrollmentStatus.Pending
                },
                new Enrollment
                {
                    StudentId = students[0].Id,
                    CourseId = courses[1].Id,
                    EnrollmentDate = DateTime.UtcNow,
                    Status = EnrollmentStatus.Enrolled
                }
            };

            foreach (var e in enrollments)
                await _enrollmentRepo.AddAsync(e);
            await _enrollmentRepo.SaveChangesAsync();
            _logger.LogInformation("Записи на курсы созданы");
        }
    }
}