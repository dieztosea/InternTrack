using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;
using InternTrack.ViewModels;

namespace InternTrack.Services
{
    public class DeploymentService : IDeploymentService
    {
        private readonly AppDbContext _context;

        public DeploymentService(AppDbContext context)
        {
            _context = context;
        }

        // READ: Students with their company and hours (search and filter)
        public async Task<List<StudentListItemViewModel>> GetStudentsAsync(
            string searchTerm,
            string status)
        {
            var students = await _context.Users
                .AsNoTracking()
                .Include(u => u.Course)
                .Where(u => u.Role == Roles.Student)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            var deployments = await _context.Deployments
                .AsNoTracking()
                .Include(d => d.Company)
                .Include(d => d.Supervisor)
                .ToListAsync();

            var sessions = await _context.AttendanceSessions
                .AsNoTracking()
                .ToListAsync();

            var items = students.Select(student =>
            {
                // Use the active deployment first, otherwise the latest one
                var deployment = deployments
                    .Where(d => d.StudentId == student.Id)
                    .OrderBy(d => d.Status == "Active" ? 0 : 1)
                    .ThenByDescending(d => d.CreatedAt)
                    .FirstOrDefault();

                return new StudentListItemViewModel
                {
                    Student = student,
                    Deployment = deployment,
                    HoursRendered = deployment == null
                        ? 0
                        : sessions
                            .Where(a => a.DeploymentId == deployment.Id)
                            .Sum(a => a.HoursCounted)
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(status))
            {
                items = items.Where(i => status == "No Company"
                    ? i.Deployment == null
                    : i.Deployment != null && i.Deployment.Status == status)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                items = items.Where(i =>
                    i.Student.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (i.Student.Course?.Name ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (i.Deployment?.Company?.Name ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return items;
        }

        public async Task<Deployment?> GetDeploymentByIdAsync(int id)
        {
            return await _context.Deployments
                .Include(d => d.Student)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Deployment?> GetActiveByStudentAsync(int studentId)
        {
            return await _context.Deployments
                .AsNoTracking()
                .Include(d => d.Company)
                .Include(d => d.Supervisor)
                .FirstOrDefaultAsync(d =>
                    d.StudentId == studentId && d.Status == "Active");
        }

        // CREATE
        public async Task CreateDeploymentAsync(Deployment deployment)
        {
            deployment.CreatedAt = DateTime.Now;

            _context.Deployments.Add(deployment);
            await _context.SaveChangesAsync();
        }

        // UPDATE
        public async Task UpdateDeploymentAsync(Deployment deployment)
        {
            var existing = await _context.Deployments
                .FirstOrDefaultAsync(d => d.Id == deployment.Id);

            if (existing == null)
            {
                return;
            }

            existing.CompanyId = deployment.CompanyId;
            existing.SupervisorId = deployment.SupervisorId;
            existing.RequiredHours = deployment.RequiredHours;
            existing.Status = deployment.Status;
            existing.StartDate = deployment.StartDate;

            await _context.SaveChangesAsync();
        }
    }
}