using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.Staff)]
    public class StudentsController : Controller
    {
        private readonly IDeploymentService _deploymentService;

        public StudentsController(IDeploymentService deploymentService)
        {
            _deploymentService = deploymentService;
        }

        // READ: Search by name, course, or company. Filter by status.
        public async Task<IActionResult> Index(string searchTerm, string status)
        {
            var items = await _deploymentService.GetStudentsAsync(
                searchTerm ?? string.Empty,
                status ?? string.Empty);

            return View(new StudentListViewModel
            {
                Items = items,
                SearchTerm = searchTerm ?? string.Empty,
                Status = status ?? string.Empty
            });
        }
    }
}