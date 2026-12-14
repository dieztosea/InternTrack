using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class StudentRequirement
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public User? Student { get; set; }

        [Required]
        [StringLength(50)]
        public string RequirementName { get; set; } = string.Empty;

        [StringLength(200)]
        public string OriginalFileName { get; set; } = string.Empty;

        [StringLength(200)]
        public string StoredFileName { get; set; } = string.Empty;

        // Pending, Approved, Returned
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        [StringLength(300)]
        public string Remarks { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}