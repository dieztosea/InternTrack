using InternTrack.ViewModels;

namespace InternTrack.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetStaffDashboardAsync();
        Task<DashboardViewModel> GetStudentDashboardAsync(int studentId);
        Task<DashboardViewModel> GetSupervisorDashboardAsync(int supervisorId);
        Task<ChartDataViewModel> GetChartsAsync();
    }
}