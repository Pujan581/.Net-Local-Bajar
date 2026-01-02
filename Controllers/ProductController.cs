using Microsoft.AspNetCore.Mvc;
using LocalBazar.Services;
using LocalBazar.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LocalBazar.Entities;
using LocalBazar.Models;
using LocalBazar.Repositories;
using LocalBazar.Utilities;

namespace LocalBazar.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IRepository<ProductCategory> _categoryRepo;
        private readonly IImageUploader _uploader;

        public ProductController(
            IProductService productService,
            IRepository<ProductCategory> categoryRepo,
            IImageUploader uploader)
        {
            _productService = productService;
            _categoryRepo = categoryRepo;
            _uploader = uploader;
        }



        [HttpGet]
        public async Task<IActionResult> Add()
        {
            ViewBag.Categories = await _categoryRepo.GetAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryRepo.GetAllAsync();
                return View(model);
            }

            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                await _productService.AddProductAsync(model, userId);

                TempData["SuccessMessage"] = "Product added successfully!";
                return RedirectToAction("Dashboard", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Categories = await _categoryRepo.GetAllAsync();
                return View(model);
            }
        }


        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();

            var vm = new ProductDetailsViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                AvailableQuantity = product.AvailableQuantity,
                CategoryName = product.Category?.Name,
                OwnerFullName = product.User?.FullName,
                OwnerEmail = product.User?.Email,
                OwnerPhone = product.User?.PhoneNumber,
                OwnerId = product.UserId,
                OwnerProfilePicture = !string.IsNullOrEmpty(product.User?.ProfilePictureUrl)
                    ? $"/Images/products/{product.User.ProfilePictureUrl}"
                    : "/Images/products/default-profile.png",
                
                OwnerCountry = product.User?.LocationCountry,
                OwnerDistrict = product.User?.LocationDistrict,
                OwnerVillageMunicipality = product.User?.LocationVillageMunicipality

            };
            return View(vm);



        }


        public async Task<IActionResult> MyProducts()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var products = await _productService.GetByUserIdAsync(userId);

            var vm = products.Select(p => new MyProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                AvailableQuantity = p.AvailableQuantity,
                CategoryName = p.Category?.Name ?? "N/A",
                IsActive = p.IsActive
            }).ToList();

            return View(vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();

            var vm = new AddProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Quantity = product.AvailableQuantity,
                CategoryId = product.CategoryId,
                ImageUrl = product.ImageUrl
            };

            ViewBag.Categories = await _categoryRepo.GetAllAsync();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AddProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryRepo.GetAllAsync();
                return View(model);
            }

            var product = await _productService.GetByIdAsync(model.Id);
            if (product == null) return NotFound();

            product.Name = model.Name;
            product.Price = model.Price;
            product.AvailableQuantity = model.Quantity;
            product.Description = model.Description;
            product.CategoryId = model.CategoryId;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                product.ImageUrl = "/images/products/" + fileName;
            }

            await _productService.UpdateProductAsync(product);

            return RedirectToAction("MyProducts");
        }


     
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productService.DeleteProductAsync(id);
            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction("MyProducts");
        }
    }
}
