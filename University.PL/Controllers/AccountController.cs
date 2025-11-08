using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using University.DAL.Entities;
using University.DAL.ViewModels.User;

namespace University.PL.Controllers
{
    public class AccountController : Controller                                                                                                                                 
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        #region Registeration
        [HttpGet]
        public IActionResult SignUp()
        
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignUp(SignUpVM model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser()
                {
                    Fname = model.FirstName,
                    Lname = model.LastName,
                    UserName = model.UserName,
                    Email = model.Email
                };
                var result = await _userManager.CreateAsync(user ,model.Password);
                if (result.Succeeded)
                {
                   await _userManager.AddToRoleAsync(user, "Student");
                    return RedirectToAction("Index", "Home");
                }
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                
            }
                return View(model);
        }
        #endregion


        #region LogIn
        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignIn(SignInVM model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user is not null)
                {
                    var flag = await _userManager.CheckPasswordAsync(user, model.Password);
                    if (flag)
                    {
                        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
                        if (result.IsLockedOut)
                            ModelState.AddModelError(string.Empty, "Your Account is Lockedout , please try again later");
                        else
                        if (result.Succeeded)
                            return RedirectToAction(nameof(HomeController.Index), "Home");
                        if (result.IsNotAllowed)
                            ModelState.AddModelError(string.Empty, "You are not allowed to login");
                    }
                }
                ModelState.AddModelError(string.Empty, "Invalid Email or Password");
            }
            return View();
        }
        #endregion


        #region LogOut
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(SignIn));
        }
        #endregion


       


    }
}
