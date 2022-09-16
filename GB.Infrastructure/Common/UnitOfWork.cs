using GB.Core.Interfaces.ICommon;
using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GB.Infrastructure.Common
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GuestBookDbContext _context;
        public IRepository<ApplicationUser> ApplicationUsers { get; private set; }
        public IRepository<Message> Messages { get; private set; }
        public IRepository<Account> Accounts { get; private set; }
        public UnitOfWork(GuestBookDbContext context)
        {
            _context = context;
            ApplicationUsers = new Repository<ApplicationUser>(_context);
            Messages = new Repository<Message>(_context);
            Accounts = new Repository<Account>(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
