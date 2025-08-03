using Employee.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Contracts.Presistence
{
    public interface IUnitOfWork : IDisposable
    {
        public IEmployeeRepository EmployeeRep { get; }

        Task SaveAsync();
    }
}
