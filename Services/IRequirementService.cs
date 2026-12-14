using InternTrack.Models;

namespace InternTrack.Services
{
    public interface IRequirementService
    {
        Task<List<StudentRequirement>> GetByStudentAsync(int studentId);
        Task<List<string>> GetUnapprovedRequirementNamesAsync(int studentId);
        Task<List<StudentRequirement>> GetAllAsync(string status, string searchTerm);
        Task<StudentRequirement?> GetByIdAsync(int id);
        Task SaveUploadAsync(
            int studentId,
            string requirementName,
            string originalFileName,
            string storedFileName);
        Task ReviewAsync(int id, bool approve, string remarks);
    }
}