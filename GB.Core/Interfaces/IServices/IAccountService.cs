using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GB.Core.Interfaces.IServices
{
    public interface IAccountService
    {
        Task<List<Account>> GetAccountsAsync();
        Task<List<Account>> GetBannedAccountsAsync();
        Task<bool> BanAccountAsync(Account account);
        Task<bool> AddAccountAsync(Account account);
        Task<bool> DeleteAccountAsync(Account account);
        Task<bool> UpdateAccountAsync(Account account);
    }
}
