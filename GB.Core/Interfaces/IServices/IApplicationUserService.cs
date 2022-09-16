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
        //Task<ApplicationUser> GetByUserNameAsync(string userName);
        Task<bool> AddUserAsync(ApplicationUser user);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> UpdateUserAsync(ApplicationUser user);
        Task<bool> BlockUserAsync(int id);
    }
}
