using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.DAL.ViewModels.User
{
    public class SignUpVM
    {
        [Required (ErrorMessage ="FirstName is required")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "LastName is required")]

        public string LastName { get; set; }
        [Required(ErrorMessage = "UserName is required")]

        public string UserName { get; set; }
        [Required (ErrorMessage ="Email is required")]
        [EmailAddress(ErrorMessage ="Invalid Email")]
        public string Email { get; set; }
        [Required (ErrorMessage ="Password is required")]
        [MinLength(5 ,ErrorMessage ="Minimum Password Length is 5")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password" , ErrorMessage ="Confirm Password doesnot match password")]
        public string ConfirmPassword { get; set; }
        public bool RememberMe { get; set; }}
}
