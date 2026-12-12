using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Ehgezly.Application.Interfaces.Irepo
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
        void Update(T entity);
        void Delete(T entity);
    }
}
