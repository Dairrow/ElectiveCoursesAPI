using ElectiveCourses.Data.Entities;
using ElectiveCourses.Repositories.Data;
using ElectiveCourses.Repositories.Interfaces;

namespace ElectiveCourses.Repositories.Implementations
{
    public class CourseImageRepository : Repository<CourseImage>, ICourseImageRepository
    {
        public CourseImageRepository(AppDbContext context) : base(context) { }
    }
}