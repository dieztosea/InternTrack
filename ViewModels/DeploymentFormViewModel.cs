using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InternTrack.ViewModels
{
    public class DeploymentFormViewModel
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a company.")]
        [Display(Name = "Company")]
        public int? CompanyId { get; set; }

        [Display(Name = "Company Supervisor")]
        public int? SupervisorId { get; set; }

        [Range(1, 2000)]
        [Display(Name = "Required Hours")]
        public int RequiredHours { get; set; } = 300;

        public string Source { get; set; } = "Student-found";
        public string Status { get; set; } = "Active";

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        public List<SelectListItem> Companies { get; set; } = new();
        public List<SelectListItem> Supervisors { get; set; } = new();
    }
}