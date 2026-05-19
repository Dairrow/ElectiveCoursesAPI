using ElectiveCourses.Data.Entities;
using ElectiveCourses.Repositories.Data;
using ElectiveCourses.Repositories.Implementations;
using ElectiveCourses.Repositories.Interfaces;

namespace Repositories.Implementations
{
    public class FacultyRepository : Repository<Faculty>, IFacultyRepository
    {
        public FacultyRepository(AppDbContext context) : base(context) { }
    }
}