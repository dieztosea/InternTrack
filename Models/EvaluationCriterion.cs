using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class EvaluationCriterion
    {
        public int Id { get; set; }

        public int TemplateId { get; set; }
        public EvaluationTemplate? Template { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 100)]
        public decimal Weight { get; set; }

        // Rating scale: 1 up to MaxRating
        [Range(2, 10)]
        public int MaxRating { get; set; } = 5;
    }
}