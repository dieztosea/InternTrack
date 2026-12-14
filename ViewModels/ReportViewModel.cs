namespace InternTrack.ViewModels
{
    // A table that can be printed or exported
    public class ReportViewModel
    {
        public string Title { get; set; } = string.Empty;
        public List<string> Columns { get; set; } = new();
        public List<List<string>> Rows { get; set; } = new();
    }
}