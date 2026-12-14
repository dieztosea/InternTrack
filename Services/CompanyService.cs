using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;

namespace InternTrack.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _context;

        public CompanyService(AppDbContext context)
        {
            _context = context;
        }

        // READ: search by name, location, field of business, or technology
        public async Task<List<Company>> GetCompaniesAsync(
            string searchTerm,
            bool verifiedOnly)
        {
            var query = _context.Companies.AsNoTracking().AsQueryable();

            if (verifiedOnly)
            {
                query = query.Where(c => c.IsVerified);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c =>
                    c.Name.Contains(searchTerm) ||
                    c.Address.Contains(searchTerm) ||
                    c.NatureOfBusiness.Contains(searchTerm) ||
                    c.Technologies.Contains(searchTerm));
            }

            return await query.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<Company?> GetCompanyByIdAsync(int id)
        {
            return await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> CompanyNameExistsAsync(
            string name,
            int? excludeId = null)
        {
            return await _context.Companies.AnyAsync(c =>
                c.Name == name &&
                (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        // CREATE
        public async Task CreateCompanyAsync(Company company)
        {
            company.CreatedAt = DateTime.Now;

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
        }

        // UPDATE
        public async Task UpdateCompanyAsync(Company company)
        {
            var existing = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == company.Id);

            if (existing == null)
            {
                return;
            }

            existing.Name = company.Name;
            existing.Address = company.Address;
            existing.ContactPerson = company.ContactPerson;
            existing.NatureOfBusiness = company.NatureOfBusiness;
            existing.Technologies = company.Technologies;
            existing.OpenSlots = company.OpenSlots;
            existing.IsVerified = company.IsVerified;

            await _context.SaveChangesAsync();
        }

        // DELETE: returns false if the company is still used
        public async Task<bool> DeleteCompanyAsync(int id)
        {
            var isUsed =
                await _context.Deployments.AnyAsync(d => d.CompanyId == id) ||
                await _context.Recommendations.AnyAsync(r => r.CompanyId == id) ||
                await _context.Users.AnyAsync(u => u.CompanyId == id) ||
                await _context.EvaluationTemplates.AnyAsync(t => t.CompanyId == id);

            if (isUsed)
            {
                return false;
            }

            var company = await _context.Companies.FindAsync(id);

            if (company != null)
            {
                _context.Companies.Remove(company);
                await _context.SaveChangesAsync();
            }

            return true;
        }

        // ---------- MOA ----------

        public async Task<List<Moa>> GetMoasAsync(int companyId)
        {
            return await _context.Moas
                .AsNoTracking()
                .Where(m => m.CompanyId == companyId)
                .OrderByDescending(m => m.EndDate)
                .ToListAsync();
        }

        public async Task AddMoaAsync(Moa moa)
        {
            _context.Moas.Add(moa);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateMoaAsync(
            int id,
            DateTime? startDate,
            DateTime? endDate,
            string notes)
        {
            var moa = await _context.Moas.FindAsync(id);

            if (moa != null)
            {
                moa.StartDate = startDate;
                moa.EndDate = endDate;
                moa.Notes = notes ?? string.Empty;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteMoaAsync(int id)
        {
            var moa = await _context.Moas.FindAsync(id);

            if (moa != null)
            {
                _context.Moas.Remove(moa);
                await _context.SaveChangesAsync();
            }
        }

        // Alerts: agreements that are about to expire or already expired
        public async Task<List<Moa>> GetExpiringMoasAsync()
        {
            var moas = await _context.Moas
                .AsNoTracking()
                .Include(m => m.Company)
                .ToListAsync();

            return moas
                .Where(m => m.Status == "Expiring" || m.Status == "Expired")
                .OrderBy(m => m.EndDate)
                .ToList();
        }
    }
}