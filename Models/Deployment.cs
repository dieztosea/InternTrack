using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class Deployment
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public User? Student { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public int? SupervisorId { get; set; }
        public User? Supervisor { get; set; }

        // Student-found or Recommended
        [StringLength(20)]
        public string Source { get; set; } = "Student-found";

        [Range(1, 2000)]
        public int RequiredHours { get; set; } = 300;

        // Active or Completed
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Today;

        public DateTime CreatedAt { get; set; }
    }
}