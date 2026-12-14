using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;

namespace InternTrack.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _hasher;

        public UserService(
            AppDbContext context,
            IPasswordHasher<User> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        // LOGIN: returns the user if the email and password are correct
        public async Task<User?> ValidateLoginAsync(
            string email,
            string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);

            if (user == null)
            {
                return null;
            }

            var result = _hasher.VerifyHashedPassword(
                user, user.PasswordHash, password);

            return result == PasswordVerificationResult.Failed ? null : user;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        // CREATE: the password is saved as a hash, never as plain text
        public async Task CreateUserAsync(User user, string password)
        {
            user.Email = user.Email.Trim();
            user.PasswordHash = _hasher.HashPassword(user, password);
            user.CreatedAt = DateTime.Now;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        // READ: Get users with search
        public async Task<List<User>> GetUsersAsync(string searchTerm)
        {
            var query = _context.Users
                .AsNoTracking()
                .Include(u => u.Course)
                .Include(u => u.Company)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u =>
                    u.FullName.Contains(searchTerm) ||
                    u.Email.Contains(searchTerm) ||
                    u.Role.Contains(searchTerm));
            }

            return await query
                .OrderBy(u => u.Role)
                .ThenBy(u => u.FullName)
                .ToListAsync();
        }

        public async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.Role == role && u.IsActive)
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }

        // Activate or deactivate an account
        public async Task ToggleActiveAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();
            }
        }
    }
}