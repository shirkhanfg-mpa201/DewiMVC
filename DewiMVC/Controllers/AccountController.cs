using DewiMVC.Models;
using DewiMVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DewiMVC.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager, RoleManager<IdentityRole> _roleManager) : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.FindByEmailAsync(vm.Email);

            if (user is null) { ModelState.AddModelError("", "Mail or Password is wrong"); return View(vm); }

            var signInResult = await _signInManager.CheckPasswordSignInAsync(user,vm.Password,false);

            if (!signInResult.Succeeded) { ModelState.AddModelError("", "Mail or password is wrong"); return View(vm); }


            return RedirectToAction("Home","Index");
        }


        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            AppUser user = new AppUser()
            {
                FullName = vm.FullName,
                UserName = vm.UserName,
                Email = vm.Email

            };

            var result = await _userManager.CreateAsync(user, vm.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", "Something went wrong");

                }
                return View(vm);
            }
            await _userManager.AddToRoleAsync(user, "Member");
            await _signInManager.SignInAsync(user, false);

            return RedirectToAction("Login", "Account");
        }

        public async Task<IActionResult> CreateRole() {
            await _roleManager.CreateAsync(new IdentityRole() { Name = "Admin" });
            await _roleManager.CreateAsync(new IdentityRole() { Name = "Moderator" });
            await _roleManager.CreateAsync(new IdentityRole() { Name = "Member" });

            return Ok("Roles Created");
        
        
        }
    }
}
