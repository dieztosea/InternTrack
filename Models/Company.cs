using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Contact Person")]
        public string ContactPerson { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Nature of Business")]
        public string NatureOfBusiness { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Required Skills / Technologies")]
        public string Technologies { get; set; } = string.Empty;

        [Range(0, 1000)]
        [Display(Name = "Open Slots")]
        public int OpenSlots { get; set; }

        // true = approved and listed in the Verified Company Directory
        public bool IsVerified { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
