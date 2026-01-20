using Cafe.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Cafe.ViewModels;
using Cafe.Utilities.Enums;

namespace Cafe.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Register(RegisterVM registerVM)
        {
            if (!ModelState.IsValid)
            {
                return View(registerVM);
            }

            AppUser appUser = new AppUser()
            {
                FullName = registerVM.FullName,
                UserName = registerVM.UserName
            };

            string userRole = UserRole.Member.ToString();

            if (!await userManager.Users.AnyAsync())
            {
                userRole = UserRole.Admin.ToString();
            }

            IdentityResult result = await userManager.CreateAsync(appUser, registerVM.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                    return View();
                }
            }

            await userManager.AddToRoleAsync(appUser, userRole);

            await signInManager.SignInAsync(appUser, false);

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Login(LoginVM loginVM)
        {
            if (!ModelState.IsValid)
            {
                return View(loginVM);
            }

            AppUser? appUser = await userManager.Users.FirstOrDefaultAsync(u => u.UserName == loginVM.UserName);

            if (appUser == null)
            {
                ModelState.AddModelError(string.Empty, "Username or Password is invalid");
                return View(loginVM);
            }

            var result = await signInManager.PasswordSignInAsync(appUser, loginVM.Password, true, true);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Username or Password is invalid");
                return View(loginVM);
            }

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> CreateRoles()
        {
            foreach(var role in Enum.GetNames(typeof(UserRole)))
            {
                if (! await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            return Content("Rollar yaradildi!");
        }
    }
}
