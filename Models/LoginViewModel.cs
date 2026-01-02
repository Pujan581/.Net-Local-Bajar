using System.ComponentModel.DataAnnotations;

namespace LocalBazar.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username or Email is required")]
        public string UsernameOrEmail { get; set; }
        [Required(ErrorMessage = "Password is required")]
        
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}