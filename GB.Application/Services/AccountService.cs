using GB.Core.Interfaces.ICommon;
using GB.Core.Interfaces.IServices;
using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GB.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AccountService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> AddAccountAsync(Account account)
        {
            try
            {
                await _unitOfWork.Accounts.Add(account);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> BanAccountAsync(int accountId)
        {
            
            try
            {
                var account = await _unitOfWork.Accounts.GetById(accountId);
                account.IsBanned = true;
                bool isbanned = await UpdateAccountAsync(account);

                if (isbanned)
                    return true;
                else
                    return false;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public Task<bool> DeleteAccountAsync(int accountId)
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
            try
            {
                _unitOfWork.Accounts.Update(account);
                return Task.FromResult(true);
            }
            catch (Exception e)
            {
                return Task.FromResult(false);
            }
        }
    }
}
