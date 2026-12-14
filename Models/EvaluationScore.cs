namespace InternTrack.Models
{
    public class EvaluationScore
    {
        public int Id { get; set; }

        public int EvaluationId { get; set; }
        public Evaluation? Evaluation { get; set; }

        public int CriterionId { get; set; }
        public EvaluationCriterion? Criterion { get; set; }

        public int Rating { get; set; }
    }
}