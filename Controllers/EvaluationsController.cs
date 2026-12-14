using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using InternTrack.Helpers;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.Supervisor + "," + Roles.Staff)]
    public class EvaluationsController : Controller
    {
        private readonly IEvaluationService _evaluationService;
        private readonly IAttendanceService _attendanceService;
        private readonly IAdminService _adminService;
        private readonly ICompanyService _companyService;

        public EvaluationsController(
            IEvaluationService evaluationService,
            IAttendanceService attendanceService,
            IAdminService adminService,
            ICompanyService companyService)
        {
            _evaluationService = evaluationService;
            _attendanceService = attendanceService;
            _adminService = adminService;
            _companyService = companyService;
        }

        // ---------- TEMPLATES (Coordinator / Administrator) ----------

        [Authorize(Roles = Roles.Staff)]
        public async Task<IActionResult> Index()
        {
            await LoadListsAsync();

            return View(await _evaluationService.GetTemplatesAsync());
        }

        [Authorize(Roles = Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTemplate(
            string name,
            int? courseId,
            int? companyId)
        {
            name = (name ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Template name is required.";
                return RedirectToAction(nameof(Index));
            }

            var id = await _evaluationService.CreateTemplateAsync(name, courseId, companyId);

            TempData["SuccessMessage"] = "Template created. Now add the criteria.";
            return RedirectToAction(nameof(Edit), new { id });
        }

        [Authorize(Roles = Roles.Staff)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var template = await _evaluationService.GetTemplateAsync(id);

            if (template == null)
            {
                return NotFound();
            }

            await LoadListsAsync();

            return View(template);
        }

        [Authorize(Roles = Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTemplate(
            int id,
            string name,
            int? courseId,
            int? companyId)
        {
            name = (name ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Template name is required.";
            }
            else
            {
                await _evaluationService.UpdateTemplateAsync(id, name, courseId, companyId);
                TempData["SuccessMessage"] = "Template updated.";
            }

            return RedirectToAction(nameof(Edit), new { id });
        }

        [Authorize(Roles = Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            var deleted = await _evaluationService.DeleteTemplateAsync(id);

            if (deleted)
            {
                TempData["SuccessMessage"] = "Template deleted.";
            }
            else
            {
                TempData["ErrorMessage"] = "This template was already used in an evaluation.";
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCriterion(
            int templateId,
            string name,
            decimal weight,
            int maxRating)
        {
            name = (name ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                weight < 1 || weight > 100 ||
                maxRating < 2 || maxRating > 10)
            {
                TempData["ErrorMessage"] =
                    "Enter a name, a weight from 1 to 100, and a scale from 2 to 10.";

                return RedirectToAction(nameof(Edit), new { id = templateId });
            }

            await _evaluationService.AddCriterionAsync(new EvaluationCriterion
            {
                TemplateId = templateId,
                Name = name,
                Weight = weight,
                MaxRating = maxRating
            });

            TempData["SuccessMessage"] = "Criterion added.";
            return RedirectToAction(nameof(Edit), new { id = templateId });
        }

        [Authorize(Roles = Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCriterion(int id, int templateId)
        {
            var deleted = await _evaluationService.DeleteCriterionAsync(id);

            if (deleted)
            {
                TempData["SuccessMessage"] = "Criterion deleted.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "This criterion was already used in an evaluation.";
            }

            return RedirectToAction(nameof(Edit), new { id = templateId });
        }

        // ---------- EVALUATE (Supervisor) ----------

        // The supervisor's interns and the evaluations already made
        [Authorize(Roles = Roles.Supervisor)]
        public async Task<IActionResult> Interns()
        {
            var supervisorId = User.GetUserId();

            ViewData["Evaluations"] = await _evaluationService
                .GetEvaluationsAsync(supervisorId);

            return View(await _attendanceService.GetSummariesAsync(supervisorId));
        }

        [Authorize(Roles = Roles.Supervisor)]
        [HttpGet]
        public async Task<IActionResult> Evaluate(int id)
        {
            var summary = await _attendanceService.GetSummaryAsync(id);

            if (summary == null ||
                summary.Deployment.SupervisorId != User.GetUserId())
            {
                return NotFound();
            }

            var template = await _evaluationService.FindTemplateForAsync(
                summary.Deployment.CompanyId,
                summary.Deployment.Student!.CourseId);

            if (template == null)
            {
                TempData["ErrorMessage"] = "No evaluation template is available yet.";
                return RedirectToAction(nameof(Interns));
            }

            return View(new EvaluateViewModel
            {
                Deployment = summary.Deployment,
                Template = template
            });
        }

        [Authorize(Roles = Roles.Supervisor)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Evaluate(
            int id,
            int templateId,
            Dictionary<int, int> ratings,
            string comments)
        {
            var summary = await _attendanceService.GetSummaryAsync(id);
            var template = await _evaluationService.GetTemplateAsync(templateId);

            if (summary == null || template == null ||
                summary.Deployment.SupervisorId != User.GetUserId())
            {
                return NotFound();
            }

            // Every criterion must be rated
            if (template.Criteria.Any(c => !ratings.ContainsKey(c.Id)))
            {
                TempData["ErrorMessage"] = "Please rate every criterion.";
                return RedirectToAction(nameof(Evaluate), new { id });
            }

            await _evaluationService.SaveEvaluationAsync(
                id, templateId, User.GetUserId(), ratings, comments);

            TempData["SuccessMessage"] = "Evaluation saved. The score was computed automatically.";
            return RedirectToAction(nameof(Interns));
        }

        // Fill the Course and Company dropdowns of the template form
        private async Task LoadListsAsync()
        {
            var courses = await _adminService.GetCoursesAsync();
            var companies = await _companyService.GetCompaniesAsync(string.Empty, true);

            ViewData["Courses"] = courses
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            ViewData["Companies"] = companies
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();
        }
    }
}