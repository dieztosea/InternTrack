using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;

namespace InternTrack.Services
{
    public class EvaluationService : IEvaluationService
    {
        private readonly AppDbContext _context;

        public EvaluationService(AppDbContext context)
        {
            _context = context;
        }

        // ---------- TEMPLATES ----------

        public async Task<List<EvaluationTemplate>> GetTemplatesAsync()
        {
            return await _context.EvaluationTemplates
                .AsNoTracking()
                .Include(t => t.Course)
                .Include(t => t.Company)
                .Include(t => t.Criteria)
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<EvaluationTemplate?> GetTemplateAsync(int id)
        {
            return await _context.EvaluationTemplates
                .AsNoTracking()
                .Include(t => t.Course)
                .Include(t => t.Company)
                .Include(t => t.Criteria)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<int> CreateTemplateAsync(
            string name,
            int? courseId,
            int? companyId)
        {
            var template = new EvaluationTemplate
            {
                Name = name,
                CourseId = courseId,
                CompanyId = companyId
            };

            _context.EvaluationTemplates.Add(template);
            await _context.SaveChangesAsync();

            return template.Id;
        }

        public async Task UpdateTemplateAsync(
            int id,
            string name,
            int? courseId,
            int? companyId)
        {
            var template = await _context.EvaluationTemplates.FindAsync(id);

            if (template != null)
            {
                template.Name = name;
                template.CourseId = courseId;
                template.CompanyId = companyId;
                await _context.SaveChangesAsync();
            }
        }

        // Returns false if the template was already used in an evaluation
        public async Task<bool> DeleteTemplateAsync(int id)
        {
            if (await _context.Evaluations.AnyAsync(e => e.TemplateId == id))
            {
                return false;
            }

            var template = await _context.EvaluationTemplates.FindAsync(id);

            if (template != null)
            {
                _context.EvaluationTemplates.Remove(template);
                await _context.SaveChangesAsync();
            }

            return true;
        }

        // ---------- CRITERIA ----------

        public async Task AddCriterionAsync(EvaluationCriterion criterion)
        {
            _context.EvaluationCriteria.Add(criterion);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteCriterionAsync(int id)
        {
            if (await _context.EvaluationScores.AnyAsync(s => s.CriterionId == id))
            {
                return false;
            }

            var criterion = await _context.EvaluationCriteria.FindAsync(id);

            if (criterion != null)
            {
                _context.EvaluationCriteria.Remove(criterion);
                await _context.SaveChangesAsync();
            }

            return true;
        }

        // Which template should the supervisor use for this intern?
        // 1. a template assigned to the company
        // 2. a template assigned to the student's program (course)
        // 3. the default template (not assigned to anyone)
        public async Task<EvaluationTemplate?> FindTemplateForAsync(
            int companyId,
            int? courseId)
        {
            var templates = await _context.EvaluationTemplates
                .AsNoTracking()
                .Include(t => t.Criteria)
                .Where(t => t.Criteria.Any())
                .ToListAsync();

            return templates.FirstOrDefault(t => t.CompanyId == companyId)
                ?? templates.FirstOrDefault(t =>
                    courseId.HasValue &&
                    t.CourseId == courseId &&
                    t.CompanyId == null)
                ?? templates.FirstOrDefault(t =>
                    t.CourseId == null && t.CompanyId == null)
                ?? templates.FirstOrDefault();
        }

        // ---------- EVALUATIONS ----------

        // Automatic score computation
        public async Task SaveEvaluationAsync(
            int deploymentId,
            int templateId,
            int evaluatorId,
            Dictionary<int, int> ratings,
            string comments)
        {
            var template = await _context.EvaluationTemplates
                .Include(t => t.Criteria)
                .FirstOrDefaultAsync(t => t.Id == templateId);

            if (template == null)
            {
                return;
            }

            var evaluation = new Evaluation
            {
                DeploymentId = deploymentId,
                TemplateId = templateId,
                EvaluatorId = evaluatorId,
                Comments = comments ?? string.Empty,
                CreatedAt = DateTime.Now
            };

            decimal earned = 0;
            var totalWeight = template.Criteria.Sum(c => c.Weight);

            foreach (var criterion in template.Criteria)
            {
                var rating = ratings.TryGetValue(criterion.Id, out var value)
                    ? Math.Clamp(value, 1, criterion.MaxRating)
                    : 1;

                evaluation.Scores.Add(new EvaluationScore
                {
                    CriterionId = criterion.Id,
                    Rating = rating
                });

                // (rating / highest rating) x weight
                earned += (decimal)rating / criterion.MaxRating * criterion.Weight;
            }

            evaluation.TotalScore = totalWeight == 0
                ? 0
                : Math.Round(earned / totalWeight * 100, 2);

            _context.Evaluations.Add(evaluation);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Evaluation>> GetEvaluationsAsync(int? supervisorId)
        {
            var query = _context.Evaluations
                .AsNoTracking()
                .Include(e => e.Template)
                .Include(e => e.Deployment)
                    .ThenInclude(d => d!.Student)
                .Include(e => e.Deployment)
                    .ThenInclude(d => d!.Company)
                .AsQueryable();

            if (supervisorId.HasValue)
            {
                query = query.Where(e => e.Deployment!.SupervisorId == supervisorId.Value);
            }

            return await query
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }
    }
}