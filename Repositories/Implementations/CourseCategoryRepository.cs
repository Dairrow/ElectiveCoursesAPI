using ElectiveCourses.Data.Entities;
using ElectiveCourses.Repositories.Data;
using ElectiveCourses.Repositories.Interfaces;

namespace ElectiveCourses.Repositories.Implementations
{
    public class CourseCategoryRepository : Repository<CourseCategory>, ICourseCategoryRepository
    {
        public CourseCategoryRepository(AppDbContext context) : base(context) { }
    }
}