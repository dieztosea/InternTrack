using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;

namespace InternTrack.Services
{
    public class WeeklyReportService : IWeeklyReportService
    {
        private readonly AppDbContext _context;

        public WeeklyReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<WeeklyReport>> GetReportsAsync(
            int? studentId,
            int? supervisorId)
        {
            var query = _context.WeeklyReports
                .AsNoTracking()
                .Include(r => r.Deployment)
                    .ThenInclude(d => d!.Student)
                .Include(r => r.Deployment)
                    .ThenInclude(d => d!.Company)
                .AsQueryable();

            if (studentId.HasValue)
            {
                query = query.Where(r => r.Deployment!.StudentId == studentId.Value);
            }

            if (supervisorId.HasValue)
            {
                query = query.Where(r => r.Deployment!.SupervisorId == supervisorId.Value);
            }

            return await query
                .OrderByDescending(r => r.WeekStart)
                .ThenBy(r => r.Deployment!.Student!.FullName)
                .ToListAsync();
        }

        // CREATE: one report for each week (a new submission replaces the old one)
        public async Task SubmitReportAsync(
            int deploymentId,
            DateTime weekStart,
            string activities)
        {
            // Move the date back to the Monday of that week
            var monday = weekStart.Date.AddDays(
                -(((int)weekStart.DayOfWeek + 6) % 7));

            var report = await _context.WeeklyReports.FirstOrDefaultAsync(r =>
                r.DeploymentId == deploymentId && r.WeekStart == monday);

            if (report == null)
            {
                report = new WeeklyReport
                {
                    DeploymentId = deploymentId,
                    WeekStart = monday
                };

                _context.WeeklyReports.Add(report);
            }

            report.Activities = activities;
            report.Status = "Submitted";
            report.ReviewerRemarks = string.Empty;
            report.SubmittedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        // REVIEW: the supervisor or the coordinator adds remarks
        public async Task ReviewReportAsync(
            int id,
            string remarks,
            int? supervisorId)
        {
            var report = await _context.WeeklyReports
                .Include(r => r.Deployment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (report == null ||
                (supervisorId.HasValue &&
                 report.Deployment!.SupervisorId != supervisorId.Value))
            {
                return;
            }

            report.Status = "Reviewed";
            report.ReviewerRemarks = remarks ?? string.Empty;

            await _context.SaveChangesAsync();
        }
    }
}