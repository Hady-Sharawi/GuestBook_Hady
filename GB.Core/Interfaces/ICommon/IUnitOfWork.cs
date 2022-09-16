using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GB.Core.Interfaces.ICommon
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<ApplicationUser> ApplicationUsers { get; }
        IRepository<Account> Accounts { get; }
        IRepository<Message> Messages { get; }

        int SaveChanges();
    }
}
