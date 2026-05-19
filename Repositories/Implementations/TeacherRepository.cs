using ElectiveCourses.Data.Entities;
using ElectiveCourses.Repositories.Data;
using ElectiveCourses.Repositories.Interfaces;

namespace ElectiveCourses.Repositories.Implementations
{
    public class TeacherRepository : Repository<Teacher>, ITeacherRepository
    {
        public TeacherRepository(AppDbContext context) : base(context) { }
    }
}