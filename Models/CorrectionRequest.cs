using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class CorrectionRequest
    {
        public int Id { get; set; }

        public int DeploymentId { get; set; }
        public Deployment? Deployment { get; set; }

        [DataType(DataType.Date)]
        public DateTime WorkDate { get; set; }

        public decimal Hours { get; set; }

        [Required]
        [StringLength(300)]
        public string Reason { get; set; } = string.Empty;

        // Pending, Approved, Rejected
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        [StringLength(300)]
        public string SupervisorRemarks { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}