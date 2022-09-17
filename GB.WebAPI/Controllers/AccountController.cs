using GB.Core.Models;
using GB.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GB.Core.Interfaces.IServices;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using GB.WebAPI.ViewModels;
using GB.Core.Interfaces.ICommon;

namespace GB.WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]

    public class AccountController : ControllerBase
    {
        private readonly UserManager<ExtendedUser> _userManager;
        //private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ExtendedUser> _signInManager;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IUnitOfWork _unitOfWork;

        public AccountController(
                              IUnitOfWork unitOfWork, UserManager<ExtendedUser> userManager,
                              SignInManager<ExtendedUser> signInManager,
                              //RoleManager<IdentityRole> roleManager,
                              IApplicationUserService applicationUserService,
                              IConfiguration configuration)
        {

            _userManager = userManager;
            _signInManager = signInManager;
            //_roleManager = roleManager;
            _applicationUserService = applicationUserService;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        [Route("Login")]
        //[Authorize(Roles = "GuestBookUser")]
        public async Task<IActionResult> Login([FromForm] LoginVM model)
        {
            await _signInManager.SignOutAsync();
            if (model == null)
                return NotFound("Model Empty");
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                return NotFound("User Not Found");
            }
            var appuser = await _applicationUserService.GetUserByIdAsync(user.ApplicationUserId);
            if (user == null)
                return NotFound("User Not Found");
            var checkPassworrd = await _userManager.CheckPasswordAsync(user, model.Password);
            if (checkPassworrd)
            {
                var roles = await _userManager.GetRolesAsync(user);
                IdentityOptions _options = new IdentityOptions();
                var claims = new List<Claim>{
               new Claim(ClaimTypes.NameIdentifier,user.UserName.ToString()),
               new Claim("UserID",user.Id.ToString()),
               new Claim("UserName",user.UserName),
               new Claim("FullName",appuser.FullName),
            };

                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
                var tokenDescriptor = new SecurityTokenDescriptor
                {

                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddDays(10),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes("9876543211234567")), SecurityAlgorithms.HmacSha256Signature)
                };
                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                var token = tokenHandler.WriteToken(securityToken);
                return Ok(new { token, roles });
            }


            return StatusCode(StatusCodes.Status400BadRequest);
        }

        [HttpPost]
        [Route("CreateAccount")]
        public async Task<IActionResult> CreateAccount([FromForm] AccountVM model)
        {
            if (model == null)
            {
                return NotFound("Model Empty");
            }
            if (ModelState.IsValid)
            {
                if (await IsUserNameExist(model.UserName))
                {
                    return BadRequest("This UserName is Taken");
                }
                ApplicationUser applicationUser = new ApplicationUser();
                applicationUser.FullName = model.FullName;
                applicationUser.DateAdded = DateTime.Now;
                
                await _applicationUserService.AddUserAsync(applicationUser);
                _unitOfWork.SaveChanges();
                var userExtended = new ExtendedUser
                {
                    UserName = model.UserName,
                    ApplicationUserId = applicationUser.Id,
                };
                var resultIdentity = await _userManager.CreateAsync(userExtended, model.Password);
                await _userManager.AddToRoleAsync(userExtended, "GuestBookUser");
                if (resultIdentity.Succeeded)
                {
                    return Ok("Account Created");
                }
                else
                {
                    return BadRequest(resultIdentity.Errors);
                }
            }
            return StatusCode(StatusCodes.Status400BadRequest);
        }
        private async Task<bool> IsUserNameExist(string userName)
        {
            ExtendedUser appUser = await _userManager.FindByNameAsync(userName);

            if (appUser != null)
                return true;
            else
                return false;
        }
    }
}
