using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;

namespace InternTrack.Services
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetCoursesAsync()
        {
            return await _context.Courses
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<bool> CourseExistsAsync(string name)
        {
            return await _context.Courses.AnyAsync(c => c.Name == name);
        }

        public async Task AddCourseAsync(string name)
        {
            _context.Courses.Add(new Course { Name = name });
            await _context.SaveChangesAsync();
        }

        // Returns false if the course is still used
        public async Task<bool> DeleteCourseAsync(int id)
        {
            var isUsed =
                await _context.Users.AnyAsync(u => u.CourseId == id) ||
                await _context.EvaluationTemplates.AnyAsync(t => t.CourseId == id);

            if (isUsed)
            {
                return false;
            }

            var course = await _context.Courses.FindAsync(id);

            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<int> GetSettingAsync(string key, int defaultValue)
        {
            var setting = await _context.SystemSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Key == key);

            return setting != null && int.TryParse(setting.Value, out var value)
                ? value
                : defaultValue;
        }

        public async Task SaveSettingAsync(string key, int value)
        {
            var setting = await _context.SystemSettings
                .FirstOrDefaultAsync(s => s.Key == key);

            if (setting == null)
            {
                _context.SystemSettings.Add(
                    new SystemSetting { Key = key, Value = value.ToString() });
            }
            else
            {
                setting.Value = value.ToString();
            }

            await _context.SaveChangesAsync();
        }
    }
}