using System.ComponentModel.DataAnnotations;

namespace InternTrack.ViewModels
{
    public class WeeklyReportFormViewModel
    {
        [Required(ErrorMessage = "Please choose the week.")]
        [DataType(DataType.Date)]
        [Display(Name = "Week Starting")]
        public DateTime WeekStart { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Please describe your activities.")]
        [StringLength(1000)]
        [Display(Name = "Accomplishments / Activities")]
        public string Activities { get; set; } = string.Empty;
    }
}