using AspNetCore.Reporting;
using Employee.Application.Application.Contants;
using Employee.Application.Contracts.Presistence;
using Employee.Application.Services.Interface;
using Employee.Domain.Models;
using Employee.Infrastructure.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AllEmployee.web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =CustomRole.MasterAdmin + "," + CustomRole.Admin)]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserNameService _userNameService;
        public EmployeeController(ApplicationDbContext dbContext, IUnitOfWork unitOfWork , IUserNameService userNameService)
        {
            _dbContext = dbContext;
            _unitOfWork = unitOfWork;
            _userNameService = userNameService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<EmployeeModel> employees = await _unitOfWork.EmployeeRep.GetAllAsync();

            return View(employees);

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeModel employee)
        {
            if (ModelState.IsValid)
            {  
                
               await _unitOfWork.EmployeeRep.Create(employee);
                await _unitOfWork.SaveAsync();
                TempData["success"] = CommonMessage.RecoredCreated;

                return RedirectToAction("Index");

            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {

            EmployeeModel employee = await _unitOfWork.EmployeeRep.GetByIdAsnc(id);
            Console.WriteLine($"CreatedBy: {employee.CreatedBy}, ModifiedBy: {employee.ModifitedBy}");
            employee.CreatedBy=await _userNameService.GetUserName(employee.CreatedBy);
            employee.ModifitedBy=await _userNameService.GetUserName(employee.ModifitedBy);
            return View(employee);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            EmployeeModel employee = await _unitOfWork.EmployeeRep.GetByIdAsnc(id);
            return View(employee);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(EmployeeModel employee)
        {

            if (ModelState.IsValid)
            {
                await _unitOfWork.EmployeeRep.Update(employee);
                await _unitOfWork.SaveAsync();
                TempData["warning"] = CommonMessage.RecoredUpdated;
            
                return RedirectToAction("Index");
            }

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {

            EmployeeModel employee = await _unitOfWork.EmployeeRep.GetByIdAsnc(id);
            return View(employee);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(EmployeeModel employee)
        {

           await _unitOfWork.EmployeeRep.Delete(employee);
            await _unitOfWork.SaveAsync();
            TempData["error"] = CommonMessage.RecoredDeleted;
            return RedirectToAction("Index");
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
            localReport.AddDataSource("EmployeeDataSet", dt);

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
