using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class WeeklyReport
    {
        public int Id { get; set; }

        public int DeploymentId { get; set; }
        public Deployment? Deployment { get; set; }

        [DataType(DataType.Date)]
        public DateTime WeekStart { get; set; }

        [Required]
        [StringLength(1000)]
        public string Activities { get; set; } = string.Empty;

        // Submitted or Reviewed
        [StringLength(20)]
        public string Status { get; set; } = "Submitted";

        [StringLength(300)]
        public string ReviewerRemarks { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; }
    }
}