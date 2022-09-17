using GB.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GB.Core.Interfaces.IServices
{
    public interface IApplicationUserService
    {
        Task<IEnumerable<ApplicationUser>> GetUsersAsync();
        Task<ApplicationUser> GetUserByIdAsync(int userId);
        Task<bool> BanUserAsync(int userId);
        Task<bool> IsBlocked(int userId);
        Task<bool> IsBanned(int userId);
        Task<bool> AddUserAsync(ApplicationUser user);
        Task<bool> DeleteUserAsync(int userId);
        Task<bool> UpdateUserAsync(ApplicationUser user);
        Task<bool> BlockUserAsync(int userId);
    }
}
