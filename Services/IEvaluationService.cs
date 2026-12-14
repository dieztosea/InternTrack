using InternTrack.Models;

namespace InternTrack.Services
{
    public interface IEvaluationService
    {
        Task<List<EvaluationTemplate>> GetTemplatesAsync();
        Task<EvaluationTemplate?> GetTemplateAsync(int id);
        Task<int> CreateTemplateAsync(string name, int? courseId, int? companyId);
        Task UpdateTemplateAsync(int id, string name, int? courseId, int? companyId);
        Task<bool> DeleteTemplateAsync(int id);
        Task AddCriterionAsync(EvaluationCriterion criterion);
        Task<bool> DeleteCriterionAsync(int id);

        Task<EvaluationTemplate?> FindTemplateForAsync(int companyId, int? courseId);
        Task SaveEvaluationAsync(
            int deploymentId,
            int templateId,
            int evaluatorId,
            Dictionary<int, int> ratings,
            string comments);
        Task<List<Evaluation>> GetEvaluationsAsync(int? supervisorId);
    }
}