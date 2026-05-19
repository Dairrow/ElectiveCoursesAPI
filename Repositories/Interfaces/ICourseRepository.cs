using ElectiveCourses.Data.Entities;

namespace ElectiveCourses.Repositories.Interfaces
{
    public interface ICourseRepository : IRepository<Course>
    {
        Task<(IEnumerable<Course> courses, int totalCount)> GetPagedAsync(
            string? search = null,
            string? sortBy = null,
            bool ascending = true,
            int page = 1,
            int pageSize = 10,
            int? categoryId = null,
            int? teacherId = null);
    }
}