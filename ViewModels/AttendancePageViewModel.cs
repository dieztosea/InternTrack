using InternTrack.Models;

namespace InternTrack.ViewModels
{
    public class AttendancePageViewModel
    {
        public AttendanceSummaryViewModel? Summary { get; set; }
        public List<AttendanceSession> Sessions { get; set; } = new();
        public List<CorrectionRequest> Corrections { get; set; } = new();
        public List<AttendanceSummaryViewModel> Interns { get; set; } = new();
        public int? SelectedStudentId { get; set; }
        public AttendanceSummaryViewModel? SelectedIntern { get; set; }
        public List<AttendanceSession> SelectedInternSessions { get; set; } = new();
    }
}