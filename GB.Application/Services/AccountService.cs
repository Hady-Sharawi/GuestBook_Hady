using GB.Core.Interfaces.ICommon;
using GB.Core.Interfaces.IServices;
using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GB.Application.Services
{
    internal class AccountService : IAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AccountService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public Task<bool> AddAccountAsync(Account account)
        {
            throw new NotImplementedException();
        }

        public Task<bool> BanAccountAsync(Account account)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAccountAsync(Account account)
        {
            throw new NotImplementedException();
        }

        public Task<List<Account>> GetAccountsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<Account>> GetBannedAccountsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAccountAsync(Account account)
        {
            throw new NotImplementedException();
        }
    }
}
