using Employee.Application.Contracts.Presistence;
using Employee.Domain.Models;
using Employee.Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Infrastructure.Repositories
{
    public class EmployeeRepository : GenericRepository<EmployeeModel>, IEmployeeRepository
    {
        public EmployeeRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task Update(EmployeeModel employee)
        {
            var ObjFromdb = await _DbContext.Employees.FirstOrDefaultAsync(x => x.EmplyeeID == employee.EmplyeeID);
            if (ObjFromdb != null)
            {
                ObjFromdb.FirstName = employee.FirstName;
                ObjFromdb.LastName = employee.LastName;
                ObjFromdb.Position = employee.Position;
                ObjFromdb.Department = employee.Department;
                ObjFromdb.DateOfHire = employee.DateOfHire;
            }
            _DbContext.Update(ObjFromdb);
        }
    }
}