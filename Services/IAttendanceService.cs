using InternTrack.Models;
using InternTrack.ViewModels;

namespace InternTrack.Services
{
    public interface IAttendanceService
    {
        Task<bool> TimeInAsync(int studentId);
        Task<bool> TimeOutAsync(int studentId);
        Task<int> CloseExpiredSessionsAsync();

        Task<AttendanceSummaryViewModel?> GetSummaryAsync(int deploymentId);
        Task<List<AttendanceSummaryViewModel>> GetSummariesAsync(int? supervisorId);
        Task<List<AttendanceSession>> GetSessionsAsync(int deploymentId, int count);

        Task RequestCorrectionAsync(CorrectionRequest request);
        Task<List<CorrectionRequest>> GetCorrectionsAsync(
            int? studentId,
            int? supervisorId);
        Task DecideCorrectionAsync(
            int id,
            bool approve,
            string remarks,
            int supervisorId);
    }
}