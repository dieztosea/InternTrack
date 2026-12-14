using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternTrack.Helpers;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.StudentOrStaff)]
    public class ProposalsController : Controller
    {
        private readonly IProposalService _proposalService;

        public ProposalsController(IProposalService proposalService)
        {
            _proposalService = proposalService;
        }

        // READ: A student sees only his or her own proposals.
        // The staff sees all proposals (with search and status filter).
        public async Task<IActionResult> Index(string searchTerm, string status)
        {
            int? studentId = User.IsInRole(Roles.Student)
                ? User.GetUserId()
                : null;

            var proposals = await _proposalService.GetProposalsAsync(
                searchTerm ?? string.Empty,
                status ?? string.Empty,
                studentId);

            return View(new ProposalListViewModel
            {
                Proposals = proposals,
                SearchTerm = searchTerm ?? string.Empty,
                Status = status ?? string.Empty
            });
        }

        // CREATE: Display form
        [Authorize(Roles = Roles.Student)]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ProposalFormViewModel());
        }

        // CREATE: Save proposal
        [Authorize(Roles = Roles.Student)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProposalFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var proposal = new CompanyProposal
            {
                StudentId = User.GetUserId(),
                CompanyName = model.CompanyName.Trim(),
                Address = model.Address.Trim(),
                ContactPerson = model.ContactPerson.Trim(),
                NatureOfBusiness = model.NatureOfBusiness.Trim(),
                SupervisorName = model.SupervisorName.Trim(),
                IntendedTasks = model.IntendedTasks.Trim()
            };

            await _proposalService.CreateProposalAsync(proposal);

            TempData["SuccessMessage"] =
                "Proposal submitted. You can track its status on this page.";

            return RedirectToAction(nameof(Index));
        }

        // REVIEW: Display the proposal and the checklist
        [Authorize(Roles = Roles.Staff)]
        [HttpGet]
        public async Task<IActionResult> Review(int id)
        {
            var proposal = await _proposalService.GetProposalByIdAsync(id);

            if (proposal == null)
            {
                return NotFound();
            }

            return View(proposal);
        }

        // REVIEW: Approve, return with remarks, or reject
        [Authorize(Roles = Roles.Staff)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(
            int id,
            ProposalReviewViewModel model)
        {
            var proposal = await _proposalService.GetProposalByIdAsync(id);

            if (proposal == null)
            {
                return NotFound();
            }

            if (proposal.Status != "Pending")
            {
                TempData["ErrorMessage"] = "This proposal was already reviewed.";
                return RedirectToAction(nameof(Index));
            }

            // The checklist must be complete before approving
            if (model.Decision == "Approve" &&
                !(model.IsLegitimate && model.IsRelevant && model.HasSupervisor))
            {
                TempData["ErrorMessage"] =
                    "Complete the checklist before approving the proposal.";

                return RedirectToAction(nameof(Review), new { id });
            }

            // Remarks are required when returning or rejecting
            if (model.Decision != "Approve" &&
                string.IsNullOrWhiteSpace(model.Remarks))
            {
                TempData["ErrorMessage"] =
                    "Please write remarks when returning or rejecting a proposal.";

                return RedirectToAction(nameof(Review), new { id });
            }

            var requirementsApproved = await _proposalService.ReviewProposalAsync(
                id,
                model.Decision,
                model.IsLegitimate,
                model.IsRelevant,
                model.HasSupervisor,
                model.Remarks);

            TempData["SuccessMessage"] = model.Decision == "Approve"
                ? requirementsApproved
                    ? "Proposal approved. The company is now in the directory and the student is deployed."
                    : "Proposal approved and the company is in the directory. The student cannot be deployed until all required documents are approved."
                : "Proposal " + (model.Decision == "Return" ? "returned" : "rejected") + ".";

            return RedirectToAction(nameof(Index));
        }
    }
}

