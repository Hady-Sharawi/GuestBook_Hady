using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GB.Core.Interfaces.ICommon
{
    public interface IRepository<T> where T : class
    {
        Task Add(T entity);
        Task<T> Get(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetAllAsync(int skip, int take);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> match, int skip, int take);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> match);
        public IQueryable<T> GetAllQueryable();
        public IQueryable<T> GetAllInclude<R>(Expression<Func<T, R>> predicateInclude);
        Task<T> GetById(int id);
        public void Update(T entity);
        void Delete(T entity);
    }
}
