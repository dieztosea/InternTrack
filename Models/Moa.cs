using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternTrack.Models
{
    public class Moa
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [StringLength(300)]
        public string Notes { get; set; } = string.Empty;

        // In Process, Active, Expiring (within 60 days), or Expired
        [NotMapped]
        public string Status
        {
            get
            {
                if (!StartDate.HasValue || !EndDate.HasValue) return "In Process";
                if (EndDate.Value.Date < DateTime.Today) return "Expired";
                if (EndDate.Value.Date <= DateTime.Today.AddDays(60)) return "Expiring";
                return "Active";
            }
        }
    }
}

