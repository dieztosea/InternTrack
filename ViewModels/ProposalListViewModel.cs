using InternTrack.Models;

namespace InternTrack.ViewModels
{
    public class ProposalListViewModel
    {
        public List<CompanyProposal> Proposals { get; set; } = new();
        public string SearchTerm { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}