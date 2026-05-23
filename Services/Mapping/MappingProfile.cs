using AutoMapper;
using ElectiveCourses.Data.Entities;
using ElectiveCourses.DTOs.Courses;
using ElectiveCourses.DTOs.Teachers;
using ElectiveCourses.DTOs.Students;
using ElectiveCourses.DTOs.Faculties;
using ElectiveCourses.DTOs.Categories;
using ElectiveCourses.DTOs.Schedules;
using ElectiveCourses.DTOs.Enrollments;

namespace ElectiveCourses.Services.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.User != null ? src.Teacher.User.FullName : null))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image != null ? src.Image.StoredPath : null));

            CreateMap<Course, CourseListDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher.User != null ? src.Teacher.User.FullName : null))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Image != null ? src.Image.StoredPath : null));

            CreateMap<CreateCourseDto, Course>();
            CreateMap<UpdateCourseDto, Course>();

            CreateMap<Teacher, TeacherDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.FacultyName, opt => opt.MapFrom(src => src.Faculty.Name));

            CreateMap<CreateTeacherDto, Teacher>();
            CreateMap<UpdateTeacherDto, Teacher>();

            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.FacultyName, opt => opt.MapFrom(src => src.Faculty.Name));

            CreateMap<CreateStudentDto, Student>();
            CreateMap<UpdateStudentDto, Student>();

            CreateMap<Faculty, FacultyDto>();
            CreateMap<CreateFacultyDto, Faculty>();
            CreateMap<UpdateFacultyDto, Faculty>();

            CreateMap<CourseCategory, CategoryDto>();
            CreateMap<CreateCategoryDto, CourseCategory>();
            CreateMap<UpdateCategoryDto, CourseCategory>();

            CreateMap<Schedule, ScheduleDto>();
            CreateMap<CreateScheduleDto, Schedule>();
            CreateMap<UpdateScheduleDto, Schedule>();

            CreateMap<Enrollment, EnrollmentDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student.User != null ? src.Student.User.FullName : null))
                .ForMember(dest => dest.CourseTitle, opt => opt.MapFrom(src => src.Course.Title))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<CreateEnrollmentDto, Enrollment>();
        }
    }
}