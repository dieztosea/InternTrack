using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;
using InternTrack.ViewModels;

namespace InternTrack.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly AppDbContext _context;
        private readonly IAdminService _adminService;

        public AttendanceService(
            AppDbContext context,
            IAdminService adminService)
        {
            _context = context;
            _adminService = adminService;
        }

        // TIME IN: open one attendance session for a student
        public async Task<bool> TimeInAsync(int studentId)
        {
            var deployment = await _context.Deployments
                .FirstOrDefaultAsync(d =>
                    d.StudentId == studentId && d.Status == "Active");

            if (deployment == null)
            {
                return false;
            }

            await CloseExpiredSessionsAsync();

            var hasOpenSession = await _context.AttendanceSessions.AnyAsync(a =>
                a.Deployment!.StudentId == studentId && a.TimeOut == null);

            if (hasOpenSession)
            {
                return false;
            }

            _context.AttendanceSessions.Add(new AttendanceSession
            {
                DeploymentId = deployment.Id,
                TimeIn = DateTime.Now
            });

            await _context.SaveChangesAsync();
            return true;
        }

        // TIME OUT: close the student's open attendance session
        public async Task<bool> TimeOutAsync(int studentId)
        {
            var session = await _context.AttendanceSessions
                .Include(a => a.Deployment)
                .Where(a => a.Deployment!.StudentId == studentId &&
                            a.TimeOut == null)
                .OrderByDescending(a => a.TimeIn)
                .FirstOrDefaultAsync();

            if (session == null)
            {
                return false;
            }

            var cap = await _adminService.GetSettingAsync("MaxHoursPerSession", 8);

            CloseSession(session, DateTime.Now, cap, false);
            await _context.SaveChangesAsync();
            return true;
        }

        // SAFEGUARD: close sessions that stayed open for too long
        public async Task<int> CloseExpiredSessionsAsync()
        {
            var cap = await _adminService.GetSettingAsync("MaxHoursPerSession", 8);
            var limit = await _adminService.GetSettingAsync("AutoLogoutAfterHours", 10);
            var cutoff = DateTime.Now.AddHours(-limit);

            var sessions = await _context.AttendanceSessions
                .Where(a => a.TimeOut == null && a.TimeIn < cutoff)
                .ToListAsync();

            foreach (var session in sessions)
            {
                CloseSession(session, session.TimeIn.AddHours(limit), cap, true);
            }

            await _context.SaveChangesAsync();

            return sessions.Count;
        }

        // Compute the hours and apply the cap
        private static void CloseSession(
            AttendanceSession session,
            DateTime timeOut,
            int cap,
            bool isAutoClosed)
        {
            var hours = (decimal)(timeOut - session.TimeIn).TotalHours;

            session.TimeOut = timeOut;
            session.HoursCounted = Math.Round(Math.Min(hours, cap), 2);
            session.IsAutoClosed = isAutoClosed;
        }

        // READ: summary of one deployment
        public async Task<AttendanceSummaryViewModel?> GetSummaryAsync(
            int deploymentId)
        {
            var deployment = await _context.Deployments
                .AsNoTracking()
                .Include(d => d.Student)
                .Include(d => d.Company)
                .FirstOrDefaultAsync(d => d.Id == deploymentId);

            if (deployment == null)
            {
                return null;
            }

            var sessions = await _context.AttendanceSessions
                .AsNoTracking()
                .Where(a => a.DeploymentId == deploymentId)
                .ToListAsync();

            return BuildSummary(deployment, sessions);
        }

        // READ: summaries of all interns (or only the interns of one supervisor)
        public async Task<List<AttendanceSummaryViewModel>> GetSummariesAsync(
            int? supervisorId)
        {
            var query = _context.Deployments
                .AsNoTracking()
                .Include(d => d.Student)
                    .ThenInclude(s => s!.Course)
                .Include(d => d.Company)
                .AsQueryable();

            if (supervisorId.HasValue)
            {
                query = query.Where(d => d.SupervisorId == supervisorId.Value);
            }

            var deployments = await query
                .OrderBy(d => d.Student!.FullName)
                .ToListAsync();

            var sessions = await _context.AttendanceSessions
                .AsNoTracking()
                .ToListAsync();

            return deployments
                .Select(d => BuildSummary(d, sessions))
                .ToList();
        }

        public async Task<List<AttendanceSession>> GetSessionsAsync(
            int deploymentId,
            int count)
        {
            return await _context.AttendanceSessions
                .AsNoTracking()
                .Where(a => a.DeploymentId == deploymentId)
                .OrderByDescending(a => a.TimeIn)
                .Take(count)
                .ToListAsync();
        }

        // Daily, weekly, and total hours
        private static AttendanceSummaryViewModel BuildSummary(
            Deployment deployment,
            List<AttendanceSession> sessions)
        {
            var today = DateTime.Today;
            var weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));

            var mine = sessions
                .Where(a => a.DeploymentId == deployment.Id)
                .ToList();

            return new AttendanceSummaryViewModel
            {
                Deployment = deployment,
                TodayHours = mine
                    .Where(a => a.TimeIn.Date == today)
                    .Sum(a => a.HoursCounted),
                WeekHours = mine
                    .Where(a => a.TimeIn.Date >= weekStart)
                    .Sum(a => a.HoursCounted),
                TotalHours = mine.Sum(a => a.HoursCounted),
                DailyTotals = mine
                    .GroupBy(a => a.TimeIn.Date)
                    .Select(group => new AttendanceDaySummaryViewModel
                    {
                        WorkDate = group.Key,
                        Hours = group.Sum(a => a.HoursCounted)
                    })
                    .OrderByDescending(day => day.WorkDate)
                    .ToList()
            };
        }

        // ---------- CORRECTIONS ----------

        public async Task RequestCorrectionAsync(CorrectionRequest request)
        {
            request.Status = "Pending";
            request.CreatedAt = DateTime.Now;

            _context.CorrectionRequests.Add(request);
            await _context.SaveChangesAsync();
        }

        public async Task<List<CorrectionRequest>> GetCorrectionsAsync(
            int? studentId,
            int? supervisorId)
        {
            var query = _context.CorrectionRequests
                .AsNoTracking()
                .Include(c => c.Deployment)
                    .ThenInclude(d => d!.Student)
                .AsQueryable();

            if (studentId.HasValue)
            {
                query = query.Where(c => c.Deployment!.StudentId == studentId.Value);
            }

            if (supervisorId.HasValue)
            {
                query = query.Where(c => c.Deployment!.SupervisorId == supervisorId.Value);
            }

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        // The supervisor approves or rejects. An approved correction adds hours.
        public async Task DecideCorrectionAsync(
            int id,
            bool approve,
            string remarks,
            int supervisorId)
        {
            var request = await _context.CorrectionRequests
                .Include(c => c.Deployment)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (request == null ||
                request.Status != "Pending" ||
                request.Deployment!.SupervisorId != supervisorId)
            {
                return;
            }

            request.Status = approve ? "Approved" : "Rejected";
            request.SupervisorRemarks = remarks ?? string.Empty;

            if (approve)
            {
                var timeIn = request.WorkDate.Date.AddHours(8);

                _context.AttendanceSessions.Add(new AttendanceSession
                {
                    DeploymentId = request.DeploymentId,
                    TimeIn = timeIn,
                    TimeOut = timeIn.AddHours((double)request.Hours),
                    HoursCounted = request.Hours,
                    IsCorrection = true
                });
            }

            await _context.SaveChangesAsync();
        }
    }
}