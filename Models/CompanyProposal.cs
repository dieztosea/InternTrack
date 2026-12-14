using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class CompanyProposal
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public User? Student { get; set; }

        [Required]
        [StringLength(100)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ContactPerson { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string NatureOfBusiness { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string SupervisorName { get; set; } = string.Empty;

        [StringLength(500)]
        public string IntendedTasks { get; set; } = string.Empty;

        // Pending, Approved, Returned, Rejected
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        // Coordinator checklist
        public bool IsLegitimate { get; set; }
        public bool IsRelevant { get; set; }
        public bool HasSupervisor { get; set; }

        [StringLength(300)]
        public string Remarks { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}

