using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternTrack.Helpers;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public HomeController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // READ: Each role sees its own dashboard
        public async Task<IActionResult> Index()
        {
            DashboardViewModel model;

            if (User.IsInRole(Roles.Student))
            {
                model = await _dashboardService
                    .GetStudentDashboardAsync(User.GetUserId());
            }
            else if (User.IsInRole(Roles.Supervisor))
            {
                model = await _dashboardService
                    .GetSupervisorDashboardAsync(User.GetUserId());
            }
            else
            {
                model = await _dashboardService.GetStaffDashboardAsync();
            }

            return View(model);
        }

        // READ: Chart data for the Coordinator and Administrator
        [Authorize(Roles = Roles.Staff)]
        [HttpGet]
        public async Task<IActionResult> Charts()
        {
            var charts = await _dashboardService.GetChartsAsync();

            return Json(charts);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}