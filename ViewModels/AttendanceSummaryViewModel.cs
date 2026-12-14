using InternTrack.Models;

namespace InternTrack.ViewModels
{
    public class AttendanceSummaryViewModel
    {
        public Deployment Deployment { get; set; } = new();
        public decimal TodayHours { get; set; }
        public decimal WeekHours { get; set; }
        public decimal TotalHours { get; set; }
        public List<AttendanceDaySummaryViewModel> DailyTotals { get; set; } = new();

        public int Percent => Deployment.RequiredHours == 0
            ? 0
            : (int)Math.Min(100, Math.Round(TotalHours / Deployment.RequiredHours * 100));
    }
}