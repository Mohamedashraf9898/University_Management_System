using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using University.DAL.Entities;
using University.DAL.ViewModels.User;

namespace University.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : Controller
    {
        public UserManager<ApplicationUser> _userManager;
        public RoleManager<IdentityRole> _roleManager;
        public AdminUsersController(UserManager<ApplicationUser> userManager , RoleManager<IdentityRole> roleManager)
        {
         _userManager = userManager;
         _roleManager = roleManager;
        }
        public IActionResult Index()
        {
           var result =  _userManager.Users.Select(u=> new UserVM
           {
               Id = u.Id,
               Email= u.Email,
               UserName= u.UserName 
           });
            return View(result);
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await  _userManager.FindByIdAsync(id);
            if (user != null)
            {
                var deletedUser = await _userManager.DeleteAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ShowRoles()
        {
            var result =  _roleManager.Roles.ToList();
            return View(result);
        }
    }
}
