using Employee.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Contracts.Presistence
{
    public interface IGenericRepository<T> where T : BaseModel
    {
        Task Create(T entity);
        Task Delete(T entity);
        Task<List<T>> Get(Expression<Func<T, bool>> predicate);
        Task<List<T>> GetAllAsync();

       IEnumerable<T> Query(Expression<Func<T, bool>> predicate);
        IEnumerable<T> Query();
        Task<T> GetByIdAsnc(Guid id);
        Task<bool> IsRecoredExits(Expression<Func<T, bool>> predicate);
    }
}
