using LocalBazar.Models.ViewModels;
using LocalBazar.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using LocalBazar.Entities;
using LocalBazar.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace LocalBazar.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegistrationViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var res = await _authService.RegisterAsync(model);
            if (!res.Success)
            {
                ModelState.AddModelError(string.Empty, res.ErrorMessage);
                return View(model);
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var res = await _authService.LoginAsync(model);
            if (!res.Success)
            {
                ModelState.AddModelError(string.Empty, res.ErrorMessage);
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, res.User.Id.ToString()),
                new Claim(ClaimTypes.Name, res.User.Username)
            };
            
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
            return RedirectToAction("Dashboard", "Home");
        }

        
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}