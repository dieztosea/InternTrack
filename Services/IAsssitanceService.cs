using InternTrack.Models;

namespace InternTrack.Services
{
    public interface IAssistanceService
    {
        Task<AssistanceRequest?> GetStudentRequestAsync(int studentId);
        Task CreateRequestAsync(int studentId, string notes);
        Task<List<AssistanceRequest>> GetOpenRequestsAsync();
        Task<AssistanceRequest?> GetRequestAsync(int id);
        Task RecommendAsync(int requestId, int companyId);
        Task ApplyAsync(int recommendationId, int studentId);
        Task<bool> ConfirmAsync(int recommendationId);
    }
}