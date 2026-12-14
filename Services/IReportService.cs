using InternTrack.ViewModels;

namespace InternTrack.Services
{
    public interface IReportService
    {
        Task<ReportViewModel?> BuildReportAsync(string type);
    }
}