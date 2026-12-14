using InternTrack.Models;
using InternTrack.ViewModels;

namespace InternTrack.Services
{
    public interface IDeploymentService
    {
        Task<List<StudentListItemViewModel>> GetStudentsAsync(
            string searchTerm,
            string status);

        Task<Deployment?> GetDeploymentByIdAsync(int id);
        Task<Deployment?> GetActiveByStudentAsync(int studentId);
        Task CreateDeploymentAsync(Deployment deployment);
        Task UpdateDeploymentAsync(Deployment deployment);
    }
}