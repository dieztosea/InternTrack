using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.Staff)]
    public class DeploymentsController : Controller
    {
        private readonly IDeploymentService _deploymentService;
        private readonly IUserService _userService;
        private readonly ICompanyService _companyService;
        private readonly IRequirementService _requirementService;

        public DeploymentsController(
            IDeploymentService deploymentService,
            IUserService userService,
            ICompanyService companyService,
            IRequirementService requirementService)
        {
            _deploymentService = deploymentService;
            _userService = userService;
            _companyService = companyService;
            _requirementService = requirementService;
        }

        // CREATE: Display form for a student
        [HttpGet]
        public async Task<IActionResult> Create(int studentId)
        {
            var students = await _userService.GetUsersByRoleAsync(Roles.Student);
            var student = students.FirstOrDefault(s => s.Id == studentId);

            if (student == null)
            {
                return NotFound();
            }

            if (await _deploymentService.GetActiveByStudentAsync(studentId) != null)
            {
                TempData["ErrorMessage"] = "This student already has an active deployment.";
                return RedirectToAction("Index", "Students");
            }

            if (!await RequirementsAreApprovedAsync(studentId))
            {
                return RedirectToAction("Index", "Students");
            }

            var model = new DeploymentFormViewModel
            {
                StudentId = student.Id,
                StudentName = student.FullName
            };

            await LoadListsAsync(model);

            return View("Form", model);
        }

        // CREATE: Save deployment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeploymentFormViewModel model)
        {
            if (!await RequirementsAreApprovedAsync(model.StudentId))
            {
                return RedirectToAction("Index", "Students");
            }

            if (!ModelState.IsValid)
            {
                await LoadListsAsync(model);
                return View("Form", model);
            }

            if (await _deploymentService.GetActiveByStudentAsync(model.StudentId) != null)
            {
                TempData["ErrorMessage"] = "This student already has an active deployment.";
                return RedirectToAction("Index", "Students");
            }

            await _deploymentService.CreateDeploymentAsync(new Deployment
            {
                StudentId = model.StudentId,
                CompanyId = model.CompanyId!.Value,
                SupervisorId = model.SupervisorId,
                Source = model.Source,
                RequiredHours = model.RequiredHours,
                Status = "Active",
                StartDate = model.StartDate
            });

            TempData["SuccessMessage"] = "Student deployed.";
            return RedirectToAction("Index", "Students");
        }

        // UPDATE: Display form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var deployment = await _deploymentService.GetDeploymentByIdAsync(id);

            if (deployment == null)
            {
                return NotFound();
            }

            var model = new DeploymentFormViewModel
            {
                Id = deployment.Id,
                StudentId = deployment.StudentId,
                StudentName = deployment.Student!.FullName,
                CompanyId = deployment.CompanyId,
                SupervisorId = deployment.SupervisorId,
                RequiredHours = deployment.RequiredHours,
                Source = deployment.Source,
                Status = deployment.Status,
                StartDate = deployment.StartDate
            };

            await LoadListsAsync(model);

            return View("Form", model);
        }

        // UPDATE: Save changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeploymentFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await LoadListsAsync(model);
                return View("Form", model);
            }

            await _deploymentService.UpdateDeploymentAsync(new Deployment
            {
                Id = model.Id,
                CompanyId = model.CompanyId!.Value,
                SupervisorId = model.SupervisorId,
                RequiredHours = model.RequiredHours,
                Status = model.Status,
                StartDate = model.StartDate
            });

            TempData["SuccessMessage"] = "Deployment updated.";
            return RedirectToAction("Index", "Students");
        }

        private async Task<bool> RequirementsAreApprovedAsync(int studentId)
        {
            var unapprovedRequirements =
                await _requirementService.GetUnapprovedRequirementNamesAsync(studentId);

            if (unapprovedRequirements.Count == 0)
            {
                return true;
            }

            TempData["ErrorMessage"] =
                "Cannot deploy this student until all required documents are approved: " +
                string.Join(", ", unapprovedRequirements) + ".";
            return false;
        }

        // Fill the Company and Supervisor dropdowns
        private async Task LoadListsAsync(DeploymentFormViewModel model)
        {
            var companies = await _companyService.GetCompaniesAsync(string.Empty, true);
            var users = await _userService.GetUsersAsync(string.Empty);

            model.Companies = companies
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            model.Supervisors = users
                .Where(u => u.Role == Roles.Supervisor && u.IsActive)
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.FullName + " (" + (u.Company?.Name ?? "no company") + ")"
                })
                .ToList();
        }
    }
}