using System.ComponentModel.DataAnnotations;

namespace LocalBazar.Models.ViewModels
{
    public class RegistrationViewModel
    {
        [Required (ErrorMessage = "FullName is required"), StringLength(100)]
        public string FullName { get; set; }
        
        [Required (ErrorMessage = "Email is required"), EmailAddress]
        public string Email { get; set; }
        
        [Required (ErrorMessage = "Username is required"), StringLength(50, MinimumLength = 3)]
        public string Username { get; set; }
        
        [Required(ErrorMessage = "Password is required"), DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }
        
        [Required (ErrorMessage = "Confirm Password is required"), DataType(DataType.Password), Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
        
        [Required(ErrorMessage = "Country Name is required")]
        public string Country { get; set; }
        
        [Required(ErrorMessage = "District Name is required")]
        public string District { get; set; }
        
        [Required(ErrorMessage = "Village/Municipality Name is required")]
        public string VillageMunicipality { get; set; }
        
        [DataType(DataType.Upload)]
        public IFormFile ProfilePictureFile { get; set; }
        
        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; }
    }
}