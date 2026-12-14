using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class Recommendation
    {
        public int Id { get; set; }

        public int AssistanceRequestId { get; set; }
        public AssistanceRequest? AssistanceRequest { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        // Recommended, Applied, Confirmed
        [StringLength(20)]
        public string Status { get; set; } = "Recommended";

        public DateTime CreatedAt { get; set; }
    }
}