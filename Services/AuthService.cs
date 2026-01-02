using LocalBazar.Models.ViewModels;
using LocalBazar.Repositories;
using LocalBazar.Utilities;
using LocalBazar.Entities;

namespace LocalBazar.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IPasswordHasher _hasher;
        private readonly IImageUploader _uploader;

        public AuthService(IUserRepository userRepo, IPasswordHasher hasher, IImageUploader uploader)
        {
            _userRepo = userRepo;
            _hasher = hasher;
            _uploader = uploader;
        }

        public async Task<(bool Success, string ErrorMessage)> RegisterAsync(RegistrationViewModel model)
        {
            var exists = await _userRepo.GetByUsernameOrEmailAsync(model.Username) ??
                         await _userRepo.GetByEmailAsync(model.Email);
            if (exists != null) return (false, "Email or username already taken.");

            var (hash, salt) = _hasher.HashPassword(model.Password);
            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Username = model.Username,
                PasswordHash = hash,
                Salt = salt,
                LocationCountry = model.Country,
                LocationDistrict = model.District,
                LocationVillageMunicipality = model.VillageMunicipality,
                PhoneNumber = model.PhoneNumber
            };

            if (model.ProfilePictureFile != null)
            {
                user.ProfilePictureUrl = await _uploader.UploadProductImageAsync(model.ProfilePictureFile);
            }

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string ErrorMessage, User User)> LoginAsync(LoginViewModel model)
        {
            var user = await _userRepo.GetByUsernameOrEmailAsync(model.UsernameOrEmail);
            if (user == null) return (false, "User not found.", null);
            if (!_hasher.Verify(model.Password, user.PasswordHash)) return (false, "Invalid credentials.", null);
            return (true, null, user);
        }
    }
}
