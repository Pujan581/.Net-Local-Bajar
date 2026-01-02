using Microsoft.AspNetCore.Mvc;
using LocalBazar.Services;
using Microsoft.AspNetCore.Authorization;

namespace LocalBazar.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        public HomeController(IProductService productService)
        {
            _productService = productService;
        }

        [Authorize]
        public async Task<IActionResult> Dashboard(string q = "")
        {
            var items = await _productService.SearchAsync(q, null, null, null);
            return View(items);
        }

        public IActionResult AboutUs() => View();
        public IActionResult PrivacyPolicy() => View();
    }
}