using ElectiveCourses.Data.Entities;
using ElectiveCourses.Repositories.Data;
using ElectiveCourses.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElectiveCourses.Repositories.Implementations
{
    public class ScheduleRepository : Repository<Schedule>, IScheduleRepository
    {
        public ScheduleRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Schedule>> GetByCourseIdAsync(int courseId)
        {
            return await DbSet
                .Where(s => s.CourseId == courseId)
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .ToListAsync();
        }
    }
}