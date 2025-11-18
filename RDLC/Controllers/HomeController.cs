using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RDLC.Models;

namespace RDLC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ReportService _reportService;
        public HomeController()
        {
            _reportService = new ReportService();
        }

        public IActionResult Index()
        {
            var employees = GetDummyEmployees();
            return View(employees);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult DownloadPdf()
        {
            var employees = GetDummyEmployees();

            var pdfBytes = _reportService.GenerateEmployeeReport(employees);

            return File(pdfBytes, "application/pdf", "EmployeeReport.pdf");
        }

        private List<Employee> GetDummyEmployees()
        {
            return new List<Employee>
            {
                new Employee { Id = 1, Name = "Rahim Uddin", Position = "Manager", AddressBangla = "ঢাকা, বাংলাদেশ" },
                new Employee { Id = 2, Name = "Karim Ali", Position = "Developer", AddressBangla = "চট্টগ্রাম" },
                new Employee { Id = 3, Name = "Samim Hossain", Position = "Software Engineer", AddressBangla = "বরিশাল" }
            };
        }
    }
}
