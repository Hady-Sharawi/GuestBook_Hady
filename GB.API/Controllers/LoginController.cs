using AutoMapper;
using GB.API.ViewModels;
using GB.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GB.API.Controllers
{
    public class LoginController : Controller
    {
        private readonly IMapper _mapper;
        private readonly UserManager<ExtendedUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ExtendedUser> _signInManager;
        public LoginController(IMapper mapper, UserManager<ExtendedUser> userManager,
                              SignInManager<ExtendedUser> signInManager,
                              RoleManager<IdentityRole> roleManager)
        {
            _mapper = mapper;

            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User?.Identity?.IsAuthenticated ?? true)
                return Redirect("/");
            else
            {
                LoginVM login = new LoginVM();
                return View(login);
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginVM login)
        {

            if (ModelState.IsValid)
            {
                ExtendedUser appUser = await _userManager.FindByNameAsync(login.UserName);

                if (appUser != null)
                {
                    await _signInManager.SignOutAsync();
                    Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(appUser, login.Password, false, true);

                    if (result.Succeeded)
                    {
                        string role = _userManager.GetRolesAsync(appUser).Result.FirstOrDefault().ToString();
                        if (role == "SuperAdmin")
                        {
                            return RedirectToAction("Index", "Home", new { area = "Admin" });
                        }
                        else if (role == "GuestBookUser")
                        {
                            return RedirectToAction("Index", "Home", new { area = "ApplicationUser" });
                        }
                    }
                }
            }
            return View(login);
        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
