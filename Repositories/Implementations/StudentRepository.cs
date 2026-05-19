using ElectiveCourses.Data.Entities;
using ElectiveCourses.Repositories.Data;
using ElectiveCourses.Repositories.Interfaces;

namespace ElectiveCourses.Repositories.Implementations
{
    public class StudentRepository : Repository<Student>, IStudentRepository
    {
        public StudentRepository(AppDbContext context) : base(context) { }
    }
}