namespace InternTrack.Models
{
    public class Evaluation
    {
        public int Id { get; set; }

        public int DeploymentId { get; set; }
        public Deployment? Deployment { get; set; }

        public int TemplateId { get; set; }
        public EvaluationTemplate? Template { get; set; }

        public int EvaluatorId { get; set; }
        public User? Evaluator { get; set; }

        // Final weighted score in percent (0 - 100)
        public decimal TotalScore { get; set; }

        public string Comments { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public List<EvaluationScore> Scores { get; set; } = new();
    }
}