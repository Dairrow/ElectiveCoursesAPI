using ElectiveCourses.Data.Entities;

namespace ElectiveCourses.Repositories.Interfaces
{
    public interface IScheduleRepository : IRepository<Schedule>
    {
        Task<IEnumerable<Schedule>> GetByCourseIdAsync(int courseId);
    }
}