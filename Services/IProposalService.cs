using InternTrack.Models;

namespace InternTrack.Services
{
    public interface IProposalService
    {
        Task<List<CompanyProposal>> GetProposalsAsync(
            string searchTerm,
            string status,
            int? studentId);

        Task<CompanyProposal?> GetProposalByIdAsync(int id);

        Task CreateProposalAsync(CompanyProposal proposal);

        Task<bool> ReviewProposalAsync(
            int id,
            string decision,
            bool isLegitimate,
            bool isRelevant,
            bool hasSupervisor,
            string remarks);
    }
}