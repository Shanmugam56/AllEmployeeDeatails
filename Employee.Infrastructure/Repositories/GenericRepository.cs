using Employee.Application.Contracts.Presistence;
using Employee.Domain.Common;
using Employee.Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseModel
    {
        protected readonly ApplicationDbContext _DbContext;
        public GenericRepository(ApplicationDbContext dbContext)
        {
           _DbContext = dbContext;
        }

        public async Task  Create(T entity)
        {
          await  _DbContext.AddAsync(entity);
        }

        public async Task Delete(T entity)
        {
            _DbContext.Remove(entity);
            await _DbContext.SaveChangesAsync();

        }

        public async Task<List<T>> Get(Expression<Func<T, bool>> predicate)
        {
            return await _DbContext.Set<T>().Where(predicate).ToListAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _DbContext.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<T> GetByIdAsnc(Guid id)
        {
            return await _DbContext.Set<T>().AsNoTracking().FirstOrDefaultAsync(x => x.EmplyeeID == id);
        }

        public async Task<bool> IsRecoredExits(Expression<Func<T, bool>> predicate)
        {
            return await _DbContext.Set<T>().Where(predicate).AnyAsync();
        }

        public IEnumerable<T> Query(Expression<Func<T, bool>> predicate)
        {
            var entites=_DbContext.Set<T>().Where(predicate).ToList();
            return entites;
        }

        public IEnumerable<T> Query()
        {
            var entites = _DbContext.Set<T>().ToList();
            return entites;
        }
    }
}
