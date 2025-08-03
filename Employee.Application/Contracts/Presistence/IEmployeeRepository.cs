using Employee.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Contracts.Presistence
{
    public interface IEmployeeRepository : IGenericRepository<EmployeeModel>
    {
        Task Update(EmployeeModel employee);
    }
}
