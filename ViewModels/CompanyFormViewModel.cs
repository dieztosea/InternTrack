using System.ComponentModel.DataAnnotations;

namespace InternTrack.ViewModels
{
    public class CompanyFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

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

        [StringLength(200)]
        [Display(Name = "Required Skills / Technologies")]
        public string Technologies { get; set; } = string.Empty;

        [Range(0, 1000)]
        [Display(Name = "Open Slots")]
        public int OpenSlots { get; set; }

        [Display(Name = "Verified (show in the directory)")]
        public bool IsVerified { get; set; } = true;
    }
}