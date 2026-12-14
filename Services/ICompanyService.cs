using InternTrack.Models;

namespace InternTrack.Services
{
    public interface ICompanyService
    {
        Task<List<Company>> GetCompaniesAsync(string searchTerm, bool verifiedOnly);
        Task<Company?> GetCompanyByIdAsync(int id);
        Task<bool> CompanyNameExistsAsync(string name, int? excludeId = null);
        Task CreateCompanyAsync(Company company);
        Task UpdateCompanyAsync(Company company);
        Task<bool> DeleteCompanyAsync(int id);

        Task<List<Moa>> GetMoasAsync(int companyId);
        Task AddMoaAsync(Moa moa);
        Task UpdateMoaAsync(int id, DateTime? startDate, DateTime? endDate, string notes);
        Task DeleteMoaAsync(int id);
        Task<List<Moa>> GetExpiringMoasAsync();
    }
}