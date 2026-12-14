using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;

namespace InternTrack.Services
{
    public class ProposalService : IProposalService
    {
        private readonly AppDbContext _context;
        private readonly IRequirementService _requirementService;

        public ProposalService(
            AppDbContext context,
            IRequirementService requirementService)
        {
            _context = context;
            _requirementService = requirementService;
        }

        // READ: Get proposals with search and status filter
        public async Task<List<CompanyProposal>> GetProposalsAsync(
            string searchTerm,
            string status,
            int? studentId)
        {
            var query = _context.CompanyProposals
                .AsNoTracking()
                .Include(p => p.Student)
                    .ThenInclude(s => s!.Course)
                .AsQueryable();

            if (studentId.HasValue)
            {
                query = query.Where(p => p.StudentId == studentId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(p => p.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p =>
                    p.CompanyName.Contains(searchTerm) ||
                    p.Student!.FullName.Contains(searchTerm) ||
                    p.Student!.Course!.Name.Contains(searchTerm));
            }

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<CompanyProposal?> GetProposalByIdAsync(int id)
        {
            return await _context.CompanyProposals
                .Include(p => p.Student)
                    .ThenInclude(s => s!.Course)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // CREATE
        public async Task CreateProposalAsync(CompanyProposal proposal)
        {
            proposal.Status = "Pending";
            proposal.CreatedAt = DateTime.Now;

            _context.CompanyProposals.Add(proposal);
            await _context.SaveChangesAsync();
        }

        // REVIEW: approve, return with remarks, or reject
        public async Task<bool> ReviewProposalAsync(
            int id,
            string decision,
            bool isLegitimate,
            bool isRelevant,
            bool hasSupervisor,
            string remarks)
        {
            var proposal = await _context.CompanyProposals
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proposal == null)
            {
                return false;
            }

            var requirementsApproved = false;
            proposal.IsLegitimate = isLegitimate;
            proposal.IsRelevant = isRelevant;
            proposal.HasSupervisor = hasSupervisor;
            proposal.Remarks = remarks ?? string.Empty;
            proposal.ReviewedAt = DateTime.Now;

            if (decision == "Approve")
            {
                proposal.Status = "Approved";

                // The approved company goes to the Verified Company Directory
                var company = await _context.Companies
                    .FirstOrDefaultAsync(c => c.Name == proposal.CompanyName);

                if (company == null)
                {
                    company = new Company
                    {
                        Name = proposal.CompanyName,
                        Address = proposal.Address,
                        ContactPerson = proposal.ContactPerson,
                        NatureOfBusiness = proposal.NatureOfBusiness,
                        IsVerified = true,
                        CreatedAt = DateTime.Now
                    };

                    _context.Companies.Add(company);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    company.IsVerified = true;
                }

                var hasDeployment = await _context.Deployments.AnyAsync(d =>
                    d.StudentId == proposal.StudentId && d.Status == "Active");
                requirementsApproved = hasDeployment ||
                    (await _requirementService.GetUnapprovedRequirementNamesAsync(
                        proposal.StudentId)).Count == 0;

                if (!hasDeployment && requirementsApproved)
                {
                    _context.Deployments.Add(new Deployment
                    {
                        StudentId = proposal.StudentId,
                        CompanyId = company.Id,
                        Source = "Student-found",
                        StartDate = DateTime.Today,
                        CreatedAt = DateTime.Now
                    });
                }
            }
            else if (decision == "Return")
            {
                proposal.Status = "Returned";
            }
            else
            {
                proposal.Status = "Rejected";
            }

            await _context.SaveChangesAsync();
            return requirementsApproved;
        }
    }
}