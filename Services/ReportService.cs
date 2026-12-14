using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;
using InternTrack.ViewModels;

namespace InternTrack.Services
{
    public class ReportService : IReportService
    {
        private readonly AppDbContext _context;
        private readonly IAttendanceService _attendanceService;
        private readonly IDeploymentService _deploymentService;
        private readonly IEvaluationService _evaluationService;

        public ReportService(
            AppDbContext context,
            IAttendanceService attendanceService,
            IDeploymentService deploymentService,
            IEvaluationService evaluationService)
        {
            _context = context;
            _attendanceService = attendanceService;
            _deploymentService = deploymentService;
            _evaluationService = evaluationService;
        }

        public async Task<ReportViewModel?> BuildReportAsync(string type)
        {
            switch (type)
            {
                case "attendance": return await AttendanceReportAsync();
                case "completion": return await CompletionReportAsync();
                case "companies": return await CompaniesReportAsync();
                case "proposals": return await ProposalsReportAsync();
                case "evaluations": return await EvaluationsReportAsync();
                default: return null;
            }
        }

        // Attendance and hours rendered per student
        private async Task<ReportViewModel> AttendanceReportAsync()
        {
            var report = new ReportViewModel
            {
                Title = "Attendance and Hours Rendered per Student",
                Columns = new List<string>
                {
                    "Student", "Course", "Company", "Required Hours",
                    "Hours Rendered", "Remaining", "Progress"
                }
            };

            var summaries = await _attendanceService.GetSummariesAsync(null);

            foreach (var s in summaries)
            {
                var remaining = Math.Max(0, s.Deployment.RequiredHours - s.TotalHours);

                report.Rows.Add(new List<string>
                {
                    s.Deployment.Student!.FullName,
                    s.Deployment.Student.Course?.Name ?? "-",
                    s.Deployment.Company!.Name,
                    s.Deployment.RequiredHours.ToString(),
                    s.TotalHours.ToString("N2"),
                    remaining.ToString("N2"),
                    s.Percent + "%"
                });
            }

            return report;
        }

        // OJT completion
        private async Task<ReportViewModel> CompletionReportAsync()
        {
            var report = new ReportViewModel
            {
                Title = "OJT Completion",
                Columns = new List<string>
                {
                    "Student", "Course", "Company", "Required Hours",
                    "Hours Rendered", "Status"
                }
            };

            var items = await _deploymentService.GetStudentsAsync("", "");

            foreach (var item in items)
            {
                var deployment = item.Deployment;
                var status = deployment == null
                    ? "Not deployed"
                    : (deployment.Status == "Completed" ||
                       item.HoursRendered >= deployment.RequiredHours)
                        ? "Completed"
                        : "In progress";

                report.Rows.Add(new List<string>
                {
                    item.Student.FullName,
                    item.Student.Course?.Name ?? "-",
                    deployment?.Company?.Name ?? "-",
                    deployment?.RequiredHours.ToString() ?? "-",
                    item.HoursRendered.ToString("N2"),
                    status
                });
            }

            return report;
        }

        // Verified company list
        private async Task<ReportViewModel> CompaniesReportAsync()
        {
            var report = new ReportViewModel
            {
                Title = "Verified Company List",
                Columns = new List<string>
                {
                    "Company", "Address", "Nature of Business", "Technologies",
                    "Contact Person", "Open Slots", "MOA Status"
                }
            };

            var companies = await _context.Companies
                .AsNoTracking()
                .Where(c => c.IsVerified)
                .OrderBy(c => c.Name)
                .ToListAsync();

            var moas = await _context.Moas.AsNoTracking().ToListAsync();

            foreach (var c in companies)
            {
                var moa = moas
                    .Where(m => m.CompanyId == c.Id)
                    .OrderByDescending(m => m.EndDate)
                    .FirstOrDefault();

                report.Rows.Add(new List<string>
                {
                    c.Name, c.Address, c.NatureOfBusiness, c.Technologies,
                    c.ContactPerson, c.OpenSlots.ToString(),
                    moa?.Status ?? "No MOA"
                });
            }

            return report;
        }

        // Proposal status
        private async Task<ReportViewModel> ProposalsReportAsync()
        {
            var report = new ReportViewModel
            {
                Title = "Company Proposal Status",
                Columns = new List<string>
                {
                    "Student", "Course", "Company", "Nature of Business",
                    "Status", "Submitted", "Reviewed"
                }
            };

            var proposals = await _context.CompanyProposals
                .AsNoTracking()
                .Include(p => p.Student)
                    .ThenInclude(s => s!.Course)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            foreach (var p in proposals)
            {
                report.Rows.Add(new List<string>
                {
                    p.Student!.FullName,
                    p.Student.Course?.Name ?? "-",
                    p.CompanyName,
                    p.NatureOfBusiness,
                    p.Status,
                    p.CreatedAt.ToString("MMM dd, yyyy"),
                    p.ReviewedAt.HasValue
                        ? p.ReviewedAt.Value.ToString("MMM dd, yyyy")
                        : "-"
                });
            }

            return report;
        }

        // Evaluation summaries
        private async Task<ReportViewModel> EvaluationsReportAsync()
        {
            var report = new ReportViewModel
            {
                Title = "Evaluation Summary",
                Columns = new List<string>
                {
                    "Student", "Company", "Template", "Score (%)", "Date"
                }
            };

            var evaluations = await _evaluationService.GetEvaluationsAsync(null);

            foreach (var e in evaluations)
            {
                report.Rows.Add(new List<string>
                {
                    e.Deployment!.Student!.FullName,
                    e.Deployment.Company!.Name,
                    e.Template!.Name,
                    e.TotalScore.ToString("N2"),
                    e.CreatedAt.ToString("MMM dd, yyyy")
                });
            }

            return report;
        }
    }
}