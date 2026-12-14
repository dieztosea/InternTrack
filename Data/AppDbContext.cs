using Microsoft.EntityFrameworkCore;
using InternTrack.Models;

namespace InternTrack.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Moa> Moas { get; set; }
        public DbSet<CompanyProposal> CompanyProposals { get; set; }
        public DbSet<AssistanceRequest> AssistanceRequests { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<StudentRequirement> StudentRequirements { get; set; }
        public DbSet<Deployment> Deployments { get; set; }
        public DbSet<AttendanceSession> AttendanceSessions { get; set; }
        public DbSet<CorrectionRequest> CorrectionRequests { get; set; }
        public DbSet<WeeklyReport> WeeklyReports { get; set; }
        public DbSet<EvaluationTemplate> EvaluationTemplates { get; set; }
        public DbSet<EvaluationCriterion> EvaluationCriteria { get; set; }
        public DbSet<Evaluation> Evaluations { get; set; }
        public DbSet<EvaluationScore> EvaluationScores { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Records that are still used cannot be deleted by accident
            foreach (var foreignKey in modelBuilder.Model
                .GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Unique values
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Company>()
                .HasIndex(c => c.Name).IsUnique();

            // One row for each requirement of each student
            modelBuilder.Entity<StudentRequirement>()
                .HasIndex(r => new { r.StudentId, r.RequirementName })
                .IsUnique();

            // Decimal precision
            modelBuilder.Entity<AttendanceSession>()
                .Property(a => a.HoursCounted).HasPrecision(8, 2);
            modelBuilder.Entity<CorrectionRequest>()
                .Property(c => c.Hours).HasPrecision(8, 2);
            modelBuilder.Entity<EvaluationCriterion>()
                .Property(c => c.Weight).HasPrecision(5, 2);
            modelBuilder.Entity<Evaluation>()
                .Property(e => e.TotalScore).HasPrecision(5, 2);

            // These child records are deleted together with their parent
            modelBuilder.Entity<Moa>()
                .HasOne(m => m.Company)
                .WithMany()
                .HasForeignKey(m => m.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EvaluationTemplate>()
                .HasMany(t => t.Criteria)
                .WithOne(c => c.Template)
                .HasForeignKey(c => c.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Evaluation>()
                .HasMany(e => e.Scores)
                .WithOne(s => s.Evaluation)
                .HasForeignKey(s => s.EvaluationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AssistanceRequest>()
                .HasMany(r => r.Recommendations)
                .WithOne(r => r.AssistanceRequest)
                .HasForeignKey(r => r.AssistanceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Settings
            modelBuilder.Entity<SystemSetting>(entity =>
            {
                entity.HasIndex(s => s.Key).IsUnique();

                // Default attendance rules
                entity.HasData(
                    new SystemSetting { Id = 1, Key = "MaxHoursPerSession", Value = "8" },
                    new SystemSetting { Id = 2, Key = "AutoLogoutAfterHours", Value = "10" });
            });

            // Default courses
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasIndex(c => c.Name).IsUnique();

                entity.HasData(
                    new Course { Id = 1, Name = "BSIT" },
                    new Course { Id = 2, Name = "BSCS" },
                    new Course { Id = 3, Name = "BSIS" },
                    new Course { Id = 4, Name = "BSEMC" });
            });
        }
    }
}