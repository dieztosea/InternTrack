using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class EvaluationTemplate
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Assigned by program (course) or by company. Both empty = default.
        public int? CourseId { get; set; }
        public Course? Course { get; set; }

        public int? CompanyId { get; set; }
        public Company? Company { get; set; }

        public List<EvaluationCriterion> Criteria { get; set; } = new();
    }
}