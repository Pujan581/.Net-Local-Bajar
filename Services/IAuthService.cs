using LocalBazar.Models.ViewModels;

namespace LocalBazar.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string ErrorMessage)> RegisterAsync(RegistrationViewModel model);
        Task<(bool Success, string ErrorMessage, LocalBazar.Entities.User User)> LoginAsync(LoginViewModel model);
    }
}