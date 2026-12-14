using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternTrack.Models;
using InternTrack.Services;
using InternTrack.ViewModels;

namespace InternTrack.Controllers
{
    [Authorize(Roles = Roles.Staff)]
    
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        public IActionResult Index()
        {
            return View();
        }

        // READ: Show the report, or export it as a CSV file (Excel can open it)
        public async Task<IActionResult> Show(string type, string export)
        {
            var report = await _reportService.BuildReportAsync(type);

            if (report == null)
            {
                return NotFound();
            }

            if (export == "csv")
            {
                var bytes = Encoding.UTF8.GetBytes(BuildCsv(report));

                return File(bytes, "text/csv", type + "-report.csv");
            }

            ViewData["Type"] = type;

            return View(report);
        }

        private static string BuildCsv(ReportViewModel report)
        {
            var builder = new StringBuilder();

            builder.AppendLine(string.Join(",", report.Columns.Select(Escape)));

            foreach (var row in report.Rows)
            {
                builder.AppendLine(string.Join(",", row.Select(Escape)));
            }

            return builder.ToString();
        }

        // Put the value in quotes so commas do not break the columns
        private static string Escape(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}