using GB.Core.Interfaces.ICommon;
using GB.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GB.Infrastructure.Common
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly GuestBookDbContext _dbContext;
        //private readonly IdentityDbContext _identityBbContext;
        private DbSet<T> _dbSet;

        public Repository(GuestBookDbContext dbContext/*, IdentityDbContext identityBbContext*/)
        {
            //_identityBbContext = identityBbContext;
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }
        public async Task Add(T entity)
        {
            await _dbSet.AddAsync(entity);
            //await _dbContext.SaveChangesAsync();
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
            //_dbContext.SaveChanges();

        }

        public async Task<T> Get(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
        public async Task<List<ExtendedUser>> GetAllIdentityAsync()
        {
            //var NameUser = await (from U in _dbContext.ApplicationUsers
            //                      join N in _dbContext.Users on U.Id equals N.ApplicationUserId
            //                      where U.Id == id
            //                      select new
            //                      {
            //                          Identity = U.Id,
            //                          empId = N.Id,

            //                      }).FirstOrDefaultAsync();
            var x = _dbContext.Users.ToListAsync(); ;
            return await _dbContext.Users.ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAllAsync(int skip, int take)
        {
            return await _dbSet.Skip(skip).Take(take).ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> match, int skip, int take)
        {
            return await _dbSet.Where(match).Skip(skip).Take(take).ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> match)
        {
            return await _dbSet.Where(match).ToListAsync();
        }
        public IQueryable<T> GetAllQueryable()
        {
            return _dbSet;
        }
        public IQueryable<T> GetAllInclude<R>(Expression<Func<T, R>> predicateInclude)
        {
            return _dbSet.Include(predicateInclude);
        }

        public async Task<T> GetById(int id)
        {
           return await _dbSet.FindAsync(id);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
            //_dbContext.SaveChanges();
        }
    }
}
