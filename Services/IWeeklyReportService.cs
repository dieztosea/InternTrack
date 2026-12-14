using InternTrack.Models;

namespace InternTrack.Services
{
    public interface IWeeklyReportService
    {
        Task<List<WeeklyReport>> GetReportsAsync(int? studentId, int? supervisorId);
        Task SubmitReportAsync(int deploymentId, DateTime weekStart, string activities);
        Task ReviewReportAsync(int id, string remarks, int? supervisorId);
    }
}