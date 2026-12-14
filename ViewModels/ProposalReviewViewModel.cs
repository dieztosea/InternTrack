namespace InternTrack.ViewModels
{
    // The coordinator's decision and checklist
    public class ProposalReviewViewModel
    {
        public bool IsLegitimate { get; set; }
        public bool IsRelevant { get; set; }
        public bool HasSupervisor { get; set; }
        public string Decision { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}