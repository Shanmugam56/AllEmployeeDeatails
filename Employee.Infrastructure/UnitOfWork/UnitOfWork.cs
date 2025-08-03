using Employee.Application.Contracts.Presistence;
using Employee.Domain.Models;
using Employee.Infrastructure.Common;
using Employee.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork

    {
        protected readonly ApplicationDbContext _dbContext;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IHttpContextAccessor _contextAccessor;
        public UnitOfWork(ApplicationDbContext dbContext , UserManager<IdentityUser> userManager, IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
            _userManager = userManager;
            _dbContext = dbContext;
            EmployeeRep = new EmployeeRepository(dbContext);
            
        }
        public IEmployeeRepository EmployeeRep {  get; private set; }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public async Task SaveAsync()
        {
            _dbContext.SaveCommonFileds(_userManager, _contextAccessor);
           await _dbContext.SaveChangesAsync();
        }
    }
}
