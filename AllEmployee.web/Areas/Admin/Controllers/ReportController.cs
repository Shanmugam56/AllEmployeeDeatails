using AspNetCore.Reporting;
using Employee.Application.Contracts.Presistence;
using Employee.Application.Services.Interface;
using Employee.Domain.Models;
using Employee.Infrastructure.Common;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace AllEmployee.web.Areas.Admin.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserNameService _userNameService;
        public ReportController(ApplicationDbContext dbContext, IUnitOfWork unitOfWork, IUserNameService userNameService)
        {
            _dbContext = dbContext;
            _unitOfWork = unitOfWork;
            _userNameService = userNameService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GenerateReport()
        {
            string mimetype = "application/pdf";
            int extension = 1;
            var path = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "EmployeeReport.rdlc");

            if (!System.IO.File.Exists(path))
                throw new FileNotFoundException("RDLC report file not found at: " + path);

            DataTable dt = await GetMyData();

            Dictionary<string, string> parameters = new Dictionary<string, string>
    {
        { "DataParam", "Employee Report" }
    };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("DataSet1", dt);

            var result = localReport.Execute(RenderType.Pdf, extension, parameters, mimetype);

            Response.Headers.Append("Content-Disposition", "inline; filename=EmployeeReport.pdf");
            return File(result.MainStream, mimetype);
        }

        public async Task<DataTable> GetMyData()
        {
            List<EmployeeModel> employees = await _unitOfWork.EmployeeRep.GetAllAsync();

            DataTable dt = new DataTable();

            dt.Columns.Add("FirstName", typeof(string));
            dt.Columns.Add("LastName", typeof(string));
            dt.Columns.Add("Department", typeof(string));
            dt.Columns.Add("Position", typeof(string));
            dt.Columns.Add("DateOfHire", typeof(DateTime));

            foreach (var emp in employees)
            {
                dt.Rows.Add(emp.FirstName, emp.LastName, emp.Department, emp.Position, emp.DateOfHire);
            }

            return dt;
        }

    }
}
