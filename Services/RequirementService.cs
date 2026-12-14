using Microsoft.EntityFrameworkCore;
using InternTrack.Data;
using InternTrack.Models;

namespace InternTrack.Services
{
    public class RequirementService : IRequirementService
    {
        private readonly AppDbContext _context;

        public RequirementService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentRequirement>> GetByStudentAsync(
            int studentId)
        {
            return await _context.StudentRequirements
                .AsNoTracking()
                .Where(r => r.StudentId == studentId)
                .ToListAsync();
        }

        public async Task<List<string>> GetUnapprovedRequirementNamesAsync(
            int studentId)
        {
            var approvedNames = await _context.StudentRequirements
                .AsNoTracking()
                .Where(r => r.StudentId == studentId && r.Status == "Approved")
                .Select(r => r.RequirementName)
                .ToListAsync();

            return RequirementTypes.All
                .Where(name => !approvedNames.Contains(name))
                .ToList();
        }

        // The coordinator's list, with filters
        public async Task<List<StudentRequirement>> GetAllAsync(
            string status,
            string searchTerm)
        {
            var query = _context.StudentRequirements
                .AsNoTracking()
                .Include(r => r.Student)
                    .ThenInclude(s => s!.Course)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(r =>
                    r.Student!.FullName.Contains(searchTerm) ||
                    r.RequirementName.Contains(searchTerm));
            }

            return await query
                .OrderByDescending(r => r.UploadedAt)
                .ToListAsync();
        }

        public async Task<StudentRequirement?> GetByIdAsync(int id)
        {
            return await _context.StudentRequirements
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // A new upload replaces the old one and goes back to Pending
        public async Task SaveUploadAsync(
            int studentId,
            string requirementName,
            string originalFileName,
            string storedFileName)
        {
            var requirement = await _context.StudentRequirements
                .FirstOrDefaultAsync(r =>
                    r.StudentId == studentId &&
                    r.RequirementName == requirementName);

            if (requirement == null)
            {
                requirement = new StudentRequirement
                {
                    StudentId = studentId,
                    RequirementName = requirementName
                };

                _context.StudentRequirements.Add(requirement);
            }

            requirement.OriginalFileName = originalFileName;
            requirement.StoredFileName = storedFileName;
            requirement.Status = "Pending";
            requirement.Remarks = string.Empty;
            requirement.UploadedAt = DateTime.Now;
            requirement.ReviewedAt = null;

            await _context.SaveChangesAsync();
        }

        // The coordinator approves or returns the document with remarks
        public async Task ReviewAsync(int id, bool approve, string remarks)
        {
            var requirement = await _context.StudentRequirements
                .FirstOrDefaultAsync(r => r.Id == id);

            if (requirement == null)
            {
                return;
            }

            requirement.Status = approve ? "Approved" : "Returned";
            requirement.Remarks = remarks ?? string.Empty;
            requirement.ReviewedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}