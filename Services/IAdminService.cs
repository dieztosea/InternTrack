using InternTrack.Models;

namespace InternTrack.Services
{
    public interface IAdminService
    {
        Task<List<Course>> GetCoursesAsync();
        Task<bool> CourseExistsAsync(string name);
        Task AddCourseAsync(string name);
        Task<bool> DeleteCourseAsync(int id);
        Task<int> GetSettingAsync(string key, int defaultValue);
        Task SaveSettingAsync(string key, int value);
    }
}