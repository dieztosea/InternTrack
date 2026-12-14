using System.ComponentModel.DataAnnotations;

namespace InternTrack.ViewModels
{
    public class ProposalFormViewModel
    {
        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(100)]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact person is required.")]
        [StringLength(100)]
        [Display(Name = "Contact Person")]
        public string ContactPerson { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nature of business is required.")]
        [StringLength(100)]
        [Display(Name = "Nature of Business")]
        public string NatureOfBusiness { get; set; } = string.Empty;

        [Required(ErrorMessage = "Supervisor name is required.")]
        [StringLength(100)]
        [Display(Name = "Supervisor")]
        public string SupervisorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please describe the intended tasks.")]
        [StringLength(500)]
        [Display(Name = "Intended Tasks")]
        public string IntendedTasks { get; set; } = string.Empty;
    }
}