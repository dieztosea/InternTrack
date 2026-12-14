using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternTrack.Helpers;
using InternTrack.Models;
using InternTrack.Services;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.StudentOrStaff)]
    public class RequirementsController : Controller
    {
        private readonly IRequirementService _requirementService;
        private readonly IWebHostEnvironment _environment;

        private static readonly string[] AllowedExtensions =
            { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx" };

        public RequirementsController(
            IRequirementService requirementService,
            IWebHostEnvironment environment)
        {
            _requirementService = requirementService;
            _environment = environment;
        }

        // READ: A student sees his or her documents.
        // The staff sees all documents (with filters).
        public async Task<IActionResult> Index(string status, string searchTerm)
        {
            ViewData["Status"] = status ?? string.Empty;
            ViewData["SearchTerm"] = searchTerm ?? string.Empty;

            List<StudentRequirement> requirements;

            if (User.IsInRole(Roles.Student))
            {
                requirements = await _requirementService
                    .GetByStudentAsync(User.GetUserId());
            }
            else
            {
                requirements = await _requirementService.GetAllAsync(
                    status ?? string.Empty,
                    searchTerm ?? string.Empty);
            }

            return View(requirements);
        }

        // UPLOAD
        [Authorize(Roles = Roles.Student)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(
            string requirementName,
            IFormFile file)
        {
            var studentId = User.GetUserId();

            if (!RequirementTypes.All.Contains(requirementName))
            {
                TempData["ErrorMessage"] = "Invalid requirement.";
                return RedirectToAction(nameof(Index));
            }

            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Please choose a file.";
                return RedirectToAction(nameof(Index));
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                TempData["ErrorMessage"] = "The file must be 5 MB or smaller.";
                return RedirectToAction(nameof(Index));
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
            {
                TempData["ErrorMessage"] =
                    "Allowed files: PDF, JPG, PNG, DOC, and DOCX.";
                return RedirectToAction(nameof(Index));
            }

            var existing = (await _requirementService.GetByStudentAsync(studentId))
                .FirstOrDefault(r => r.RequirementName == requirementName);

            if (existing != null && existing.Status == "Approved")
            {
                TempData["ErrorMessage"] = "This requirement is already approved.";
                return RedirectToAction(nameof(Index));
            }

            // Save the file with a random name
            var folder = Path.Combine(_environment.ContentRootPath, "Uploads");
            Directory.CreateDirectory(folder);

            var storedName = Guid.NewGuid().ToString() + extension;

            using (var stream = new FileStream(
                Path.Combine(folder, storedName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            await _requirementService.SaveUploadAsync(
                studentId,
                requirementName,
                Path.GetFileName(file.FileName),
                storedName);

            TempData["SuccessMessage"] =
                requirementName + " uploaded. Wait for the coordinator's approval.";

            return RedirectToAction(nameof(Index));
        }

        // DOWNLOAD: the owner or the staff only
        public async Task<IActionResult> Download(int id)
        {
            var requirement = await _requirementService.GetByIdAsync(id);

            if (requirement == null)
            {
                return NotFound();
            }

            if (User.IsInRole(Roles.Student) &&
                requirement.StudentId != User.GetUserId())
            {
                return Forbid();
            }

            var path = Path.Combine(
                _environment.ContentRootPath,
                "Uploads",
                requirement.StoredFileName);

            if (!System.IO.File.Exists(path))
            {
                return NotFound();
            }

            return PhysicalFile(
                path,
                "application/octet-stream",
                requirement.OriginalFileName);
        }

        // REVIEW: approve or return with remarks
        [Authorize(Roles = Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(
            int id,
            string decision,
            string remarks)
        {
            var approve = decision == "Approve";

            if (!approve && string.IsNullOrWhiteSpace(remarks))
            {
                TempData["ErrorMessage"] = "Please write remarks when returning a document.";
                return RedirectToAction(nameof(Index));
            }

            await _requirementService.ReviewAsync(id, approve, remarks);

            TempData["SuccessMessage"] = approve
                ? "Requirement approved."
                : "Requirement returned to the student.";

            return RedirectToAction(nameof(Index));
        }
    }
}