namespace InternTrack.ViewModels
{
    public class StudentListViewModel
    {
        public List<StudentListItemViewModel> Items { get; set; } = new();
        public string SearchTerm { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}