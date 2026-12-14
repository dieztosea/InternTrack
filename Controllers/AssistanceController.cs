using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternTrack.Helpers;
using InternTrack.Models;
using InternTrack.Services;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.StudentOrStaff)]
    
    public class AssistanceController : Controller
    {
        private readonly IAssistanceService _assistanceService;
        private readonly ICompanyService _companyService;

        public AssistanceController(
            IAssistanceService assistanceService,
            ICompanyService companyService)
        {
            _assistanceService = assistanceService;
            _companyService = companyService;
        }

        // STUDENT: See my request and the recommended companies
        [Authorize(Roles = Roles.Student)]
        public async Task<IActionResult> Index()
        {
            var request = await _assistanceService
                .GetStudentRequestAsync(User.GetUserId());

            return View(request);
        }

        // STUDENT: Ask the coordinator for help
        [Authorize(Roles = Roles.Student)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestHelp(string notes)
        {
            await _assistanceService.CreateRequestAsync(
                User.GetUserId(),
                (notes ?? string.Empty).Trim());

            TempData["SuccessMessage"] =
                "Request sent. The OJT Coordinator will recommend companies.";

            return RedirectToAction(nameof(Index));
        }

        // STUDENT: Apply to a recommended company
        [Authorize(Roles = Roles.Student)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int id)
        {
            await _assistanceService.ApplyAsync(id, User.GetUserId());

            TempData["SuccessMessage"] =
                "Application sent. Wait for the coordinator to confirm.";

            return RedirectToAction(nameof(Index));
        }

        // COORDINATOR: Queue of students who need help
        [Authorize(Roles = Roles.Staff)]
        public async Task<IActionResult> Queue()
        {
            return View(await _assistanceService.GetOpenRequestsAsync());
        }

        // COORDINATOR: Search the verified directory and recommend
        [Authorize(Roles = Roles.Staff)]
        [HttpGet]
        public async Task<IActionResult> Recommend(int id, string searchTerm)
        {
            var request = await _assistanceService.GetRequestAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            var companies = await _companyService.GetCompaniesAsync(
                searchTerm ?? string.Empty, true);

            ViewData["Companies"] = companies
                .Where(c => c.OpenSlots > 0)
                .ToList();
            ViewData["SearchTerm"] = searchTerm ?? string.Empty;

            return View(request);
        }

        [Authorize(Roles = Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Recommend(int id, int companyId)
        {
            await _assistanceService.RecommendAsync(id, companyId);

            TempData["SuccessMessage"] = "Company recommended to the student.";

            return RedirectToAction(nameof(Recommend), new { id });
        }

        // COORDINATOR: Confirm the placement
        [Authorize(Roles = Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            if (!await _assistanceService.ConfirmAsync(id))
            {
                TempData["ErrorMessage"] =
                    "Placement could not be confirmed. Ensure the recommendation is awaiting confirmation and all required documents are approved.";
                return RedirectToAction(nameof(Queue));
            }

            TempData["SuccessMessage"] =
                "Placement confirmed. The student is now deployed.";

            return RedirectToAction(nameof(Queue));
        }
    }
}