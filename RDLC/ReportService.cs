using Microsoft.Reporting.NETCore;
using RDLC.Models;

namespace RDLC
{
    public class ReportService
    {
        public byte[] GenerateEmployeeReport(List<Employee> employees)
        {
            var localReport = new LocalReport();
            localReport.ReportPath = "Reports/EmployeeReport.rdlc";

            localReport.DataSources.Add(new ReportDataSource("EmployeeDataset", employees));

            return localReport.Render("PDF");
        }
    }
}
