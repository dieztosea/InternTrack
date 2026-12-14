using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InternTrack.Models;

namespace InternTrack.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(
            AppDbContext context,
            IPasswordHasher<User> hasher)
        {
            // First administrator
            if (!await context.Users.AnyAsync(u => u.Role == Roles.Administrator))
            {
                var admin = new User
                {
                    FullName = "System Administrator",
                    Email = "admin@interntrack.local",
                    Role = Roles.Administrator,
                    CreatedAt = DateTime.Now
                };

                admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");
                context.Users.Add(admin);
            }

            // Default evaluation template (five criteria, 20% each)
            if (!await context.EvaluationTemplates.AnyAsync())
            {
                var template = new EvaluationTemplate
                {
                    Name = "Standard OJT Evaluation"
                };

                var names = new[]
                {
                    "Quality of Work",
                    "Punctuality and Attendance",
                    "Attitude and Professionalism",
                    "Teamwork and Communication",
                    "Initiative and Learning"
                };

                foreach (var name in names)
                {
                    template.Criteria.Add(new EvaluationCriterion
                    {
                        Name = name,
                        Weight = 20,
                        MaxRating = 5
                    });
                }

                context.EvaluationTemplates.Add(template);
            }

            await context.SaveChangesAsync();
        }
    }
}