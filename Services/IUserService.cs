using InternTrack.Models;

namespace InternTrack.Services
{
    public interface IUserService
    {
        Task<User?> ValidateLoginAsync(string email, string password);
        Task<bool> EmailExistsAsync(string email);
        Task CreateUserAsync(User user, string password);
        Task<List<User>> GetUsersAsync(string searchTerm);
        Task<List<User>> GetUsersByRoleAsync(string role);
        Task ToggleActiveAsync(int id);
    }
}