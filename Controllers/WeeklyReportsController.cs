using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternTrack.Helpers;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.AllRoles)]
    public class WeeklyReportsController : Controller
    {
        private readonly IWeeklyReportService _reportService;
        private readonly IDeploymentService _deploymentService;

        public WeeklyReportsController(
            IWeeklyReportService reportService,
            IDeploymentService deploymentService)
        {
            _reportService = reportService;
            _deploymentService = deploymentService;
        }

        // READ: Student = own reports, Supervisor = reports of the interns,
        // Coordinator and Administrator = all reports
        public async Task<IActionResult> Index()
        {
            int? studentId = User.IsInRole(Roles.Student) ? User.GetUserId() : null;
            int? supervisorId = User.IsInRole(Roles.Supervisor) ? User.GetUserId() : null;

            var reports = await _reportService.GetReportsAsync(studentId, supervisorId);

            return View(reports);
        }

        // CREATE: Display form
        [Authorize(Roles = Roles.Student)]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new WeeklyReportFormViewModel());
        }

        // CREATE: Save report
        [Authorize(Roles = Roles.Student)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WeeklyReportFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var deployment = await _deploymentService
                .GetActiveByStudentAsync(User.GetUserId());

            if (deployment == null)
            {
                ModelState.AddModelError(string.Empty, "You do not have an active deployment.");
                return View(model);
            }

            await _reportService.SubmitReportAsync(
                deployment.Id,
                model.WeekStart,
                model.Activities.Trim());

            TempData["SuccessMessage"] = "Weekly report submitted.";
            return RedirectToAction(nameof(Index));
        }

        // REVIEW: Supervisors and coordinators
        [Authorize(Roles = Roles.Supervisor + "," + Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(int id, string remarks)
        {
            int? supervisorId = User.IsInRole(Roles.Supervisor) ? User.GetUserId() : null;

            await _reportService.ReviewReportAsync(id, remarks, supervisorId);

            TempData["SuccessMessage"] = "Report marked as reviewed.";
            return RedirectToAction(nameof(Index));
        }
    }
}