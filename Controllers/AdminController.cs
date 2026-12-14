using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using InternTrack.Helpers;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.Administrator)]
    
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly IAdminService _adminService;
        private readonly ICompanyService _companyService;

        public AdminController(
            IUserService userService,
            IAdminService adminService,
            ICompanyService companyService)
        {
            _userService = userService;
            _adminService = adminService;
            _companyService = companyService;
        }

        // ---------- USERS ----------

        public async Task<IActionResult> Users(string searchTerm)
        {
            ViewData["SearchTerm"] = searchTerm ?? string.Empty;

            var users = await _userService.GetUsersAsync(searchTerm ?? string.Empty);

            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> CreateUser()
        {
            var model = new UserFormViewModel();
            await LoadListsAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(UserFormViewModel model)
        {
            if (!Roles.All.Contains(model.Role))
            {
                ModelState.AddModelError("Role", "Please select a valid role.");
            }

            if (model.Role == Roles.Student && !model.CourseId.HasValue)
            {
                ModelState.AddModelError("CourseId", "A student needs a course.");
            }

            if (model.Role == Roles.Supervisor && !model.CompanyId.HasValue)
            {
                ModelState.AddModelError("CompanyId", "A supervisor needs a company.");
            }

            if (await _userService.EmailExistsAsync(model.Email.Trim()))
            {
                ModelState.AddModelError("Email", "Email is already registered.");
            }

            if (!ModelState.IsValid)
            {
                await LoadListsAsync(model);
                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = model.Email,
                Role = model.Role,
                CourseId = model.Role == Roles.Student ? model.CourseId : null,
                CompanyId = model.Role == Roles.Supervisor ? model.CompanyId : null
            };

            await _userService.CreateUserAsync(user, model.Password);

            TempData["SuccessMessage"] = "User account created.";
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            // You cannot deactivate your own account
            if (id == User.GetUserId())
            {
                TempData["ErrorMessage"] = "You cannot deactivate your own account.";
                return RedirectToAction(nameof(Users));
            }

            await _userService.ToggleActiveAsync(id);

            TempData["SuccessMessage"] = "Account status updated.";
            return RedirectToAction(nameof(Users));
        }

        // ---------- COURSES ----------

        public async Task<IActionResult> Courses()
        {
            return View(await _adminService.GetCoursesAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCourse(string name)
        {
            name = (name ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["ErrorMessage"] = "Course name is required.";
            }
            else if (await _adminService.CourseExistsAsync(name))
            {
                TempData["ErrorMessage"] = "That course already exists.";
            }
            else
            {
                await _adminService.AddCourseAsync(name);
                TempData["SuccessMessage"] = "Course added.";
            }

            return RedirectToAction(nameof(Courses));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var deleted = await _adminService.DeleteCourseAsync(id);

            if (deleted)
            {
                TempData["SuccessMessage"] = "Course deleted.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "That course is still used by students or evaluation templates.";
            }

            return RedirectToAction(nameof(Courses));
        }

        // ---------- ATTENDANCE RULES ----------

        public async Task<IActionResult> Settings()
        {
            ViewData["MaxHours"] = await _adminService
                .GetSettingAsync("MaxHoursPerSession", 8);
            ViewData["AutoLogout"] = await _adminService
                .GetSettingAsync("AutoLogoutAfterHours", 10);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(
            int maxHoursPerSession,
            int autoLogoutAfterHours)
        {
            if (maxHoursPerSession < 1 || maxHoursPerSession > 24 ||
                autoLogoutAfterHours < 1 || autoLogoutAfterHours > 24)
            {
                TempData["ErrorMessage"] = "Please enter values from 1 to 24 hours.";
                return RedirectToAction(nameof(Settings));
            }

            await _adminService.SaveSettingAsync("MaxHoursPerSession", maxHoursPerSession);
            await _adminService.SaveSettingAsync("AutoLogoutAfterHours", autoLogoutAfterHours);

            TempData["SuccessMessage"] = "Attendance rules saved.";
            return RedirectToAction(nameof(Settings));
        }

        // Fill the Course and Company dropdowns
        private async Task LoadListsAsync(UserFormViewModel model)
        {
            var courses = await _adminService.GetCoursesAsync();
            var companies = await _companyService.GetCompaniesAsync(string.Empty, true);

            model.Courses = courses
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            model.Companies = companies
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();
        }
    }
}