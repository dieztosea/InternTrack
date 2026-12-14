using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;
using InternTrack.ViewModels;

namespace InternTrack.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;
        private readonly ICompanyService _companyService;
        private readonly IAttendanceService _attendanceService;

        public DashboardService(
            AppDbContext context,
            ICompanyService companyService,
            IAttendanceService attendanceService)
        {
            _context = context;
            _companyService = companyService;
            _attendanceService = attendanceService;
        }

        // Coordinator and Administrator
        public async Task<DashboardViewModel> GetStaffDashboardAsync()
        {
            var totalStudents = await _context.Users
                .CountAsync(u => u.Role == Roles.Student && u.IsActive);

            var deployedStudents = await _context.Deployments
                .Select(d => d.StudentId)
                .Distinct()
                .CountAsync();

            return new DashboardViewModel
            {
                TotalStudents = totalStudents,
                StudentsWithoutCompany = Math.Max(0, totalStudents - deployedStudents),
                PendingProposals = await _context.CompanyProposals
                    .CountAsync(p => p.Status == "Pending"),
                OpenAssistanceRequests = await _context.AssistanceRequests
                    .CountAsync(r => r.Status != "Placed"),
                PendingRequirements = await _context.StudentRequirements
                    .CountAsync(r => r.Status == "Pending"),
                ExpiringMoas = await _companyService.GetExpiringMoasAsync()
            };
        }

        // Student
        public async Task<DashboardViewModel> GetStudentDashboardAsync(int studentId)
        {
            var model = new DashboardViewModel();

            model.LatestProposal = await _context.CompanyProposals
                .AsNoTracking()
                .Where(p => p.StudentId == studentId)
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync();

            model.Deployment = await _context.Deployments
                .AsNoTracking()
                .Include(d => d.Company)
                .Include(d => d.Supervisor)
                .Where(d => d.StudentId == studentId)
                .OrderBy(d => d.Status == "Active" ? 0 : 1)
                .ThenByDescending(d => d.CreatedAt)
                .FirstOrDefaultAsync();

            if (model.Deployment != null)
            {
                model.Attendance = await _attendanceService
                    .GetSummaryAsync(model.Deployment.Id);
            }

            model.ApprovedRequirements = await _context.StudentRequirements
                .CountAsync(r => r.StudentId == studentId &&
                                 r.Status == "Approved");

            return model;
        }

        // Company Supervisor
        public async Task<DashboardViewModel> GetSupervisorDashboardAsync(
            int supervisorId)
        {
            return new DashboardViewModel
            {
                Interns = await _attendanceService.GetSummariesAsync(supervisorId),
                PendingCorrections = await _context.CorrectionRequests
                    .CountAsync(c => c.Status == "Pending" &&
                                     c.Deployment!.SupervisorId == supervisorId),
                PendingReports = await _context.WeeklyReports
                    .CountAsync(r => r.Status == "Submitted" &&
                                     r.Deployment!.SupervisorId == supervisorId)
            };
        }

        // Data for the six charts
        public async Task<ChartDataViewModel> GetChartsAsync()
        {
            var charts = new ChartDataViewModel();

            // 1. Company proposals per status
            var proposalStatuses = await _context.CompanyProposals
                .Select(p => p.Status).ToListAsync();

            charts.Proposals = CountByCategory(
                new[] { "Pending", "Approved", "Returned", "Rejected" },
                proposalStatuses);

            // 2. Placements by source, and students without a company
            var sources = await _context.Deployments
                .Select(d => d.Source).ToListAsync();

            charts.Placements = CountByCategory(
                new[] { "Student-found", "Recommended" },
                sources);

            var totalStudents = await _context.Users
                .CountAsync(u => u.Role == Roles.Student && u.IsActive);
            var deployedStudents = await _context.Deployments
                .Select(d => d.StudentId).Distinct().CountAsync();

            charts.Placements.Labels.Add("No company");
            charts.Placements.Values.Add(Math.Max(0, totalStudents - deployedStudents));

            // 3. Attendance and hours progress (percent of required hours)
            var summaries = await _attendanceService.GetSummariesAsync(null);

            foreach (var summary in summaries)
            {
                charts.Hours.Labels.Add(summary.Deployment.Student!.FullName);
                charts.Hours.Values.Add(summary.Percent);
            }

            // 4. MOA status
            var moas = await _context.Moas.AsNoTracking().ToListAsync();

            charts.Moas = CountByCategory(
                new[] { "In Process", "Active", "Expiring", "Expired" },
                moas.Select(m => m.Status).ToList());

            // 5. Requirements by status
            var requirementStatuses = await _context.StudentRequirements
                .Select(r => r.Status).ToListAsync();

            charts.Requirements = CountByCategory(
                new[] { "Pending", "Approved", "Returned" },
                requirementStatuses);

            // 6. Average evaluation score per criterion (in percent)
            var scores = await _context.EvaluationScores
                .AsNoTracking()
                .Include(s => s.Criterion)
                .ToListAsync();

            foreach (var group in scores.GroupBy(s => s.Criterion!.Name))
            {
                charts.EvaluationScores.Labels.Add(group.Key);
                charts.EvaluationScores.Values.Add(Math.Round(
                    group.Average(s => (decimal)s.Rating / s.Criterion!.MaxRating * 100), 1));
            }

            return charts;
        }

        // Count how many values belong to each category
        private static ChartSeries CountByCategory(
            IEnumerable<string> categories,
            List<string> values)
        {
            var series = new ChartSeries();

            foreach (var category in categories)
            {
                series.Labels.Add(category);
                series.Values.Add(values.Count(v => v == category));
            }

            return series;
        }
    }
}