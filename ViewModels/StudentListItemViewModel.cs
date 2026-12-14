using InternTrack.Models;

namespace InternTrack.ViewModels
{
    public class StudentListItemViewModel
    {
        public User Student { get; set; } = new();
        public Deployment? Deployment { get; set; }
        public decimal HoursRendered { get; set; }
    }
}