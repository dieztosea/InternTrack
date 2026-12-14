using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IAdminService _adminService;

        public AccountController(
            IUserService userService,
            IAdminService adminService)
        {
            _userService = userService;
            _adminService = adminService;
        }

        // LOGIN: Display form
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel());
        }

        // LOGIN: Check the email and password
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userService.ValidateLoginAsync(
                model.Email.Trim(), model.Password);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email or password.");

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // REGISTER: Display form (students only)
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            var model = new RegisterViewModel();
            await LoadCoursesAsync(model);

            return View(model);
        }

        // REGISTER: Save the student account
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCoursesAsync(model);
                return View(model);
            }

            if (await _userService.EmailExistsAsync(model.Email.Trim()))
            {
                ModelState.AddModelError("Email", "Email is already registered.");

                await LoadCoursesAsync(model);
                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = model.Email,
                Role = Roles.Student,
                CourseId = model.CourseId
            };

            await _userService.CreateUserAsync(user, model.Password);

            TempData["SuccessMessage"] = "Account created. You can now log in.";

            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private async Task LoadCoursesAsync(RegisterViewModel model)
        {
            var courses = await _adminService.GetCoursesAsync();

            model.Courses = courses
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();
        }
    }
}