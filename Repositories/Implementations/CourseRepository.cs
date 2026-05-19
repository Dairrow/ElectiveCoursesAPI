using ElectiveCourses.Data.Entities;
using ElectiveCourses.Repositories.Data;
using ElectiveCourses.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElectiveCourses.Repositories.Implementations
{
    public class CourseRepository : Repository<Course>, ICourseRepository
    {
        public CourseRepository(AppDbContext context) : base(context) { }

        public override async Task<Course?> GetByIdAsync(int id)
        {
            return await DbSet
                .Include(c => c.Teacher)
                .Include(c => c.Category)
                .Include(c => c.Image)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public override async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await DbSet
                .Include(c => c.Teacher)
                .Include(c => c.Category)
                .Include(c => c.Image)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Course> courses, int totalCount)> GetPagedAsync(
            string? search = null,
            string? sortBy = null,
            bool ascending = true,
            int page = 1,
            int pageSize = 10,
            int? categoryId = null,
            int? teacherId = null)
        {
            var query = DbSet
                .Include(c => c.Teacher)
                .Include(c => c.Category)
                .Include(c => c.Image)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(c => c.CategoryId == categoryId.Value);

            if (teacherId.HasValue)
                query = query.Where(c => c.TeacherId == teacherId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c =>
                    c.Title.ToLower().Contains(term) ||
                    (c.Description != null && c.Description.ToLower().Contains(term)));
            }

            query = sortBy?.ToLower() switch
            {
                "title" => ascending
                    ? query.OrderBy(c => c.Title)
                    : query.OrderByDescending(c => c.Title),
                "maxstudents" => ascending
                    ? query.OrderBy(c => c.MaxStudents)
                    : query.OrderByDescending(c => c.MaxStudents),
                "teacher" => ascending
                    ? query.OrderBy(c => c.Teacher.User.FullName)
                    : query.OrderByDescending(c => c.Teacher.User.FullName),
                _ => ascending
                    ? query.OrderBy(c => c.Id)
                    : query.OrderByDescending(c => c.Id)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}