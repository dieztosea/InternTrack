namespace InternTrack.ViewModels
{
    // One list of labels with one list of values (used by the charts)
    public class ChartSeries
    {
        public List<string> Labels { get; set; } = new();
        public List<decimal> Values { get; set; } = new();
    }

    public class ChartDataViewModel
    {
        public ChartSeries Proposals { get; set; } = new();
        public ChartSeries Placements { get; set; } = new();
        public ChartSeries Hours { get; set; } = new();
        public ChartSeries Moas { get; set; } = new();
        public ChartSeries Requirements { get; set; } = new();
        public ChartSeries EvaluationScores { get; set; } = new();
    }
}