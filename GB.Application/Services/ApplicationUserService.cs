//using GB.Application.Identity;
using GB.Core.Interfaces.ICommon;
using GB.Core.Interfaces.IServices;
using GB.Core.Models;
//using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GB.Application.Services
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        //private readonly UserManager<ExtendedUser> _userManager;
        public ApplicationUserService(IUnitOfWork unitOfWork/*, UserManager<ExtendedUser> userManager*/)
        {
            _unitOfWork = unitOfWork;
            //_userManager = userManager;
        }
        public async Task<bool> AddUserAsync(ApplicationUser user)
        {
            try
            {
                await _unitOfWork.ApplicationUsers.Add(user);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> BlockUserAsync(int id)
        {
            try
            {
                var user = await _unitOfWork.ApplicationUsers.GetById(id);
                user.IsBlocked = true;
                _unitOfWork.ApplicationUsers.Update(user);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                var user = await _unitOfWork.ApplicationUsers.GetById(id);
                user.IsDeleted = true;
                _unitOfWork.ApplicationUsers.Update(user);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        //public Task<ApplicationUser> GetByUserNameAsync(string userName)
        //{
        //    throw new NotImplementedException();
        //}

        public async Task<IEnumerable<ApplicationUser>> GetUsersAsync()
        {
            try
            {
                var users = await _unitOfWork.ApplicationUsers.GetAllAsync();
                return users;
            }
            catch (Exception e)
            {
                IEnumerable<ApplicationUser> emptyUsers = new List<ApplicationUser>();
                return emptyUsers;
            }
        }

        public Task<bool> UpdateUserAsync(ApplicationUser user)
        {
            try
            {
                _unitOfWork.ApplicationUsers.Update(user);
                return Task.FromResult(true);
            }
            catch (Exception e)
            {
                return Task.FromResult(false);
            }
        }
    }
}
