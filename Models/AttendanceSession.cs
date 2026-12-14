namespace InternTrack.Models
{
    public class AttendanceSession
    {
        public int Id { get; set; }

        public int DeploymentId { get; set; }
        public Deployment? Deployment { get; set; }

        public DateTime TimeIn { get; set; }
        public DateTime? TimeOut { get; set; }

        public decimal HoursCounted { get; set; }

        // true = closed automatically by the attendance timeout safeguard
        public bool IsAutoClosed { get; set; }

        // true = created from an approved correction request
        public bool IsCorrection { get; set; }
    }
}