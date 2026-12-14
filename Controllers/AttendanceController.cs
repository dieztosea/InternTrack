using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternTrack.Helpers;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.AllRoles)]
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IDeploymentService _deploymentService;

        public AttendanceController(
            IAttendanceService attendanceService,
            IDeploymentService deploymentService)
        {
            _attendanceService = attendanceService;
            _deploymentService = deploymentService;
        }

        // READ: Each role sees its own attendance summary
        public async Task<IActionResult> Index(int? studentId)
        {
            var page = new AttendancePageViewModel();

            if (User.IsInRole(Roles.Student))
            {
                var currentStudentId = User.GetUserId();
                var deployment = await _deploymentService.GetActiveByStudentAsync(currentStudentId);

                if (deployment != null)
                {
                    page.Summary = await _attendanceService.GetSummaryAsync(deployment.Id);
                    page.Sessions = await _attendanceService.GetSessionsAsync(deployment.Id, 30);
                }

                page.Corrections = await _attendanceService.GetCorrectionsAsync(currentStudentId, null);
            }
            else if (User.IsInRole(Roles.Supervisor))
            {
                var supervisorId = User.GetUserId();

                page.Interns = await _attendanceService.GetSummariesAsync(supervisorId);
                page.Corrections = await _attendanceService.GetCorrectionsAsync(null, supervisorId);
            }
            else
            {
                page.Interns = await _attendanceService.GetSummariesAsync(null);
            }

            if (!User.IsInRole(Roles.Student) && studentId.HasValue)
            {
                var selectedIntern = page.Interns.FirstOrDefault(summary =>
                    summary.Deployment.StudentId == studentId.Value);

                if (selectedIntern != null)
                {
                    page.SelectedStudentId = studentId;
                    page.SelectedIntern = selectedIntern;
                    page.SelectedInternSessions = await _attendanceService
                        .GetSessionsAsync(selectedIntern.Deployment.Id, 30);
                }
            }

            return View(page);
        }

        // STUDENT: Manually record time in
        [Authorize(Roles = Roles.Student)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TimeIn()
        {
            var studentId = User.GetUserId();
            var deployment = await _deploymentService.GetActiveByStudentAsync(studentId);

            if (deployment == null)
            {
                TempData["ErrorMessage"] = "You do not have an active deployment.";
            }
            else if (await _attendanceService.TimeInAsync(studentId))
            {
                TempData["SuccessMessage"] = "Time in recorded.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "You already have an open attendance session. Please time out first.";
            }

            return RedirectToAction(nameof(Index));
        }

        // STUDENT: Manually record time out
        [Authorize(Roles = Roles.Student)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TimeOut()
        {
            if (await _attendanceService.TimeOutAsync(User.GetUserId()))
            {
                TempData["SuccessMessage"] = "Time out recorded.";
            }
            else
            {
                TempData["ErrorMessage"] = "You do not have an open attendance session.";
            }

            return RedirectToAction(nameof(Index));
        }

        // STUDENT: Request a correction for a missed or incorrect record
        [Authorize(Roles = Roles.Student)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestCorrection(
            DateTime workDate,
            decimal hours,
            string reason)
        {
            var deployment = await _deploymentService
                .GetActiveByStudentAsync(User.GetUserId());

            if (deployment == null)
            {
                TempData["ErrorMessage"] = "You do not have an active deployment.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(reason) ||
                hours <= 0 || hours > 12 ||
                workDate.Date > DateTime.Today)
            {
                TempData["ErrorMessage"] =
                    "Enter a past date, hours from 0.5 to 12, and the reason.";
                return RedirectToAction(nameof(Index));
            }

            await _attendanceService.RequestCorrectionAsync(new CorrectionRequest
            {
                DeploymentId = deployment.Id,
                WorkDate = workDate.Date,
                Hours = hours,
                Reason = reason.Trim()
            });

            TempData["SuccessMessage"] = "Correction request sent to your supervisor.";
            return RedirectToAction(nameof(Index));
        }

        // SUPERVISOR: Approve or reject a correction request
        [Authorize(Roles = Roles.Supervisor)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Decide(
            int id,
            string decision,
            string remarks)
        {
            await _attendanceService.DecideCorrectionAsync(
                id,
                decision == "Approve",
                remarks,
                User.GetUserId());

            TempData["SuccessMessage"] = "Correction request " +
                (decision == "Approve" ? "approved" : "rejected") + ".";

            return RedirectToAction(nameof(Index));
        }
    }
}