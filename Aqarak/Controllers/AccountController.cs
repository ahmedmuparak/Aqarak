using Aqarak.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Aqarak.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterUserViewModel Model)
        {
            if(ModelState.IsValid)
            {
                ApplicationUser AppUser = new ApplicationUser();
                AppUser.UserName = Model.Email; ;
                AppUser.Email = Model.Email;
                AppUser.FullName = Model.FullName;


                IdentityResult result =await userManager.CreateAsync(AppUser,Model.Password);

                if(result.Succeeded)
                {
                    await userManager.AddClaimAsync(AppUser,
                        new System.Security.Claims.Claim("FullName", AppUser.FullName));

                    await signInManager.SignInAsync(AppUser, false);

                    return RedirectToAction("Index", "Home");
                }
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
            }
            return View("Register", Model);
        }

        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogIn(LogInUserViewModel Model)
        {
            if (ModelState.IsValid)
            {
                var user=await userManager.FindByNameAsync(Model.Email);
                if (user == null)
                {
                    ModelState.AddModelError("", "Invalid attempt");
                    return View(Model);
                }
                var result = await signInManager.PasswordSignInAsync(Model.Email, Model.Password, Model.RememberMe, false);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "Invalid attempt");
            }
            return View("LogIn", Model);
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
