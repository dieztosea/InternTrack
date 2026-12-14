using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.Staff)]
    public class CompaniesController : Controller
    {
        private readonly ICompanyService _companyService;

        public CompaniesController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        // READ: The directory (search by name, location, field, or technology)
        public async Task<IActionResult> Index(string searchTerm, bool verifiedOnly)
        {
            ViewData["SearchTerm"] = searchTerm ?? string.Empty;
            ViewData["VerifiedOnly"] = verifiedOnly;

            var companies = await _companyService.GetCompaniesAsync(
                searchTerm ?? string.Empty, verifiedOnly);

            return View(companies);
        }

        // READ: Company profile and its MOAs
        public async Task<IActionResult> Details(int id)
        {
            var company = await _companyService.GetCompanyByIdAsync(id);

            if (company == null)
            {
                return NotFound();
            }

            ViewData["Moas"] = await _companyService.GetMoasAsync(id);

            return View(company);
        }

        // CREATE: Display form
        [HttpGet]
        public IActionResult Create()
        {
            return View("Form", new CompanyFormViewModel());
        }

        // CREATE: Save company
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompanyFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Form", model);
            }

            if (await _companyService.CompanyNameExistsAsync(model.Name.Trim()))
            {
                ModelState.AddModelError("Name", "Company already exists.");
                return View("Form", model);
            }

            await _companyService.CreateCompanyAsync(MapToCompany(model));

            TempData["SuccessMessage"] = "Company added.";
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: Display form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var company = await _companyService.GetCompanyByIdAsync(id);

            if (company == null)
            {
                return NotFound();
            }

            return View("Form", new CompanyFormViewModel
            {
                Id = company.Id,
                Name = company.Name,
                Address = company.Address,
                ContactPerson = company.ContactPerson,
                NatureOfBusiness = company.NatureOfBusiness,
                Technologies = company.Technologies,
                OpenSlots = company.OpenSlots,
                IsVerified = company.IsVerified
            });
        }

        // UPDATE: Save changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CompanyFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View("Form", model);
            }

            if (await _companyService.CompanyNameExistsAsync(model.Name.Trim(), id))
            {
                ModelState.AddModelError("Name", "Company already exists.");
                return View("Form", model);
            }

            await _companyService.UpdateCompanyAsync(MapToCompany(model));

            TempData["SuccessMessage"] = "Company updated.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // DELETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _companyService.DeleteCompanyAsync(id);

            if (deleted)
            {
                TempData["SuccessMessage"] = "Company deleted.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "That company is still used by deployments, recommendations, or users.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ---------- MOA ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMoa(
            int companyId,
            DateTime? startDate,
            DateTime? endDate,
            string notes)
        {
            if (startDate.HasValue && endDate.HasValue && endDate < startDate)
            {
                TempData["ErrorMessage"] = "The end date cannot be earlier than the start date.";
                return RedirectToAction(nameof(Details), new { id = companyId });
            }

            await _companyService.AddMoaAsync(new Moa
            {
                CompanyId = companyId,
                StartDate = startDate,
                EndDate = endDate,
                Notes = notes ?? string.Empty
            });

            TempData["SuccessMessage"] = "MOA added.";
            return RedirectToAction(nameof(Details), new { id = companyId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateMoa(
            int id,
            int companyId,
            DateTime? startDate,
            DateTime? endDate,
            string notes)
        {
            if (startDate.HasValue && endDate.HasValue && endDate < startDate)
            {
                TempData["ErrorMessage"] = "The end date cannot be earlier than the start date.";
                return RedirectToAction(nameof(Details), new { id = companyId });
            }

            await _companyService.UpdateMoaAsync(id, startDate, endDate, notes);

            TempData["SuccessMessage"] = "MOA updated.";
            return RedirectToAction(nameof(Details), new { id = companyId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMoa(int id, int companyId)
        {
            await _companyService.DeleteMoaAsync(id);

            TempData["SuccessMessage"] = "MOA deleted.";
            return RedirectToAction(nameof(Details), new { id = companyId });
        }

        // Convert the form data into a Company
        private static Company MapToCompany(CompanyFormViewModel model)
        {
            return new Company
            {
                Id = model.Id,
                Name = model.Name.Trim(),
                Address = model.Address.Trim(),
                ContactPerson = model.ContactPerson.Trim(),
                NatureOfBusiness = model.NatureOfBusiness.Trim(),
                Technologies = (model.Technologies ?? string.Empty).Trim(),
                OpenSlots = model.OpenSlots,
                IsVerified = model.IsVerified
            };
        }
    }
}