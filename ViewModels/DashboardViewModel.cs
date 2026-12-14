using InternTrack.Models;

namespace InternTrack.ViewModels
{
    public class DashboardViewModel
    {
        // Coordinator / Administrator
        public int TotalStudents { get; set; }
        public int StudentsWithoutCompany { get; set; }
        public int PendingProposals { get; set; }
        public int OpenAssistanceRequests { get; set; }
        public int PendingRequirements { get; set; }
        public List<Moa> ExpiringMoas { get; set; } = new();

        // Student
        public CompanyProposal? LatestProposal { get; set; }
        public Deployment? Deployment { get; set; }
        public AttendanceSummaryViewModel? Attendance { get; set; }
        public int ApprovedRequirements { get; set; }

        // Supervisor
        public List<AttendanceSummaryViewModel> Interns { get; set; } = new();
        public int PendingCorrections { get; set; }
        public int PendingReports { get; set; }
    }
}