using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class AssistanceRequest
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public User? Student { get; set; }

        [StringLength(300)]
        public string Notes { get; set; } = string.Empty;

        // Open, Recommended, Placed
        [StringLength(20)]
        public string Status { get; set; } = "Open";

        public DateTime CreatedAt { get; set; }

        public List<Recommendation> Recommendations { get; set; } = new();
    }
}