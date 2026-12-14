using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;

namespace InternTrack.Services
{
    public class AssistanceService : IAssistanceService
    {
        private readonly AppDbContext _context;
        private readonly IRequirementService _requirementService;

        public AssistanceService(
            AppDbContext context,
            IRequirementService requirementService)
        {
            _context = context;
            _requirementService = requirementService;
        }

        // The latest request of a student, with the recommended companies
        public async Task<AssistanceRequest?> GetStudentRequestAsync(
            int studentId)
        {
            return await _context.AssistanceRequests
                .AsNoTracking()
                .Include(r => r.Recommendations)
                    .ThenInclude(x => x.Company)
                .Where(r => r.StudentId == studentId)
                .OrderByDescending(r => r.CreatedAt)
                .FirstOrDefaultAsync();
        }

        // CREATE: only one unfinished request at a time
        public async Task CreateRequestAsync(int studentId, string notes)
        {
            var hasRequest = await _context.AssistanceRequests.AnyAsync(r =>
                r.StudentId == studentId && r.Status != "Placed");

            if (hasRequest)
            {
                return;
            }

            _context.AssistanceRequests.Add(new AssistanceRequest
            {
                StudentId = studentId,
                Notes = notes ?? string.Empty,
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        // The coordinator's queue
        public async Task<List<AssistanceRequest>> GetOpenRequestsAsync()
        {
            return await _context.AssistanceRequests
                .AsNoTracking()
                .Include(r => r.Student)
                    .ThenInclude(s => s!.Course)
                .Include(r => r.Recommendations)
                    .ThenInclude(x => x.Company)
                .Where(r => r.Status != "Placed")
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<AssistanceRequest?> GetRequestAsync(int id)
        {
            return await _context.AssistanceRequests
                .AsNoTracking()
                .Include(r => r.Student)
                    .ThenInclude(s => s!.Course)
                .Include(r => r.Recommendations)
                    .ThenInclude(x => x.Company)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // The coordinator recommends a verified company
        public async Task RecommendAsync(int requestId, int companyId)
        {
            var request = await _context.AssistanceRequests
                .Include(r => r.Recommendations)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null ||
                request.Recommendations.Any(r => r.CompanyId == companyId))
            {
                return;
            }

            request.Recommendations.Add(new Recommendation
            {
                CompanyId = companyId,
                CreatedAt = DateTime.Now
            });

            request.Status = "Recommended";
            await _context.SaveChangesAsync();
        }

        // The student applies to a recommended company
        public async Task ApplyAsync(int recommendationId, int studentId)
        {
            var recommendation = await _context.Recommendations
                .Include(r => r.AssistanceRequest)
                .FirstOrDefaultAsync(r => r.Id == recommendationId);

            if (recommendation == null ||
                recommendation.AssistanceRequest!.StudentId != studentId ||
                recommendation.Status != "Recommended")
            {
                return;
            }

            recommendation.Status = "Applied";
            await _context.SaveChangesAsync();
        }

        // The coordinator confirms: the student is deployed to the company
        public async Task<bool> ConfirmAsync(int recommendationId)
        {
            var recommendation = await _context.Recommendations
                .Include(r => r.AssistanceRequest)
                .Include(r => r.Company)
                .FirstOrDefaultAsync(r => r.Id == recommendationId);

            if (recommendation == null || recommendation.Status != "Applied")
            {
                return false;
            }

            var studentId = recommendation.AssistanceRequest!.StudentId;
            var hasDeployment = await _context.Deployments.AnyAsync(d =>
                d.StudentId == studentId && d.Status == "Active");

            if (!hasDeployment &&
                (await _requirementService.GetUnapprovedRequirementNamesAsync(
                    studentId)).Count > 0)
            {
                return false;
            }

            recommendation.Status = "Confirmed";
            recommendation.AssistanceRequest!.Status = "Placed";

            if (recommendation.Company!.OpenSlots > 0)
            {
                recommendation.Company.OpenSlots--;
            }

            if (!hasDeployment)
            {
                _context.Deployments.Add(new Deployment
                {
                    StudentId = studentId,
                    CompanyId = recommendation.CompanyId,
                    Source = "Recommended",
                    StartDate = DateTime.Today,
                    CreatedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}