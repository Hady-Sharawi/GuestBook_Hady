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
        public async Task<bool> IsBanned(int userId)
        {
            try
            {
                var user = await _unitOfWork.ApplicationUsers.GetById(userId);
                
                if (user.IsBanned)
                    return true;
                else
                    return false;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public async Task<bool> IsBlocked(int userId)
        {
            try
            {
                var user = await _unitOfWork.ApplicationUsers.GetById(userId);

                if (user.IsBlocked)
                    return true;
                else
                    return false;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public async Task<bool> BanUserAsync(int userId)
        {
            try
            {
                var user = await _unitOfWork.ApplicationUsers.GetById(userId);
                user.IsBanned = true;
                bool isBanned = await UpdateUserAsync(user);
                if (isBanned)
                    return true;
                else
                    return false;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> BlockUserAsync(int userId)
        {
            try
            {
                var user = await _unitOfWork.ApplicationUsers.GetById(userId);
                user.IsBlocked = true;
                bool isBlocked = await UpdateUserAsync(user);
                if (isBlocked)
                    return true;
                else
                    return false;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                var user = await _unitOfWork.ApplicationUsers.GetById(userId);
                user.IsDeleted = true;
                bool isDeleted = await UpdateUserAsync(user);
                if (isDeleted)
                    return true;
                else
                    return false;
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

        public async Task<ApplicationUser> GetUserByIdAsync(int userId)
        {
            try
            {
                var user = await _unitOfWork.ApplicationUsers.GetById(userId);
                return user;
            }
            catch (Exception e)
            {
                ApplicationUser emptyUser = new ApplicationUser();
                return emptyUser;
            }
        }
    }
}
