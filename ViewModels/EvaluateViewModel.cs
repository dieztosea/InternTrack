using InternTrack.Models;

namespace InternTrack.ViewModels
{
    public class EvaluateViewModel
    {
        public Deployment Deployment { get; set; } = new();
        public EvaluationTemplate Template { get; set; } = new();
    }
}