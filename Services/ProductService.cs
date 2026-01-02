using LocalBazar.Models.ViewModels;
using LocalBazar.Repositories;
using LocalBazar.Entities;
using LocalBazar.Utilities;

namespace LocalBazar.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly IRepository<ProductCategory> _categoryRepo;
        private readonly IImageUploader _uploader;
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepo, IRepository<ProductCategory> categoryRepo,
            IImageUploader uploader)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _uploader = uploader;
        }
        public async Task AddProductAsync(AddProductViewModel model, int userId)
        {
            var existing = (await _productRepo.GetByUserIdAsync(userId))
                .FirstOrDefault(p => p.Name == model.Name);

            if (existing != null)
                throw new Exception("You already added a product with this name.");

            var product = new Product
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                AvailableQuantity = model.Quantity,
                CategoryId = model.CategoryId,
                UserId = userId
            };

            if (model.ImageFile != null)
            {
                product.ImageUrl = await _uploader.UploadProductImageAsync(model.ImageFile);
            }

            await _productRepo.AddAsync(product);
            await _productRepo.SaveChangesAsync();
        }


        public async Task<IEnumerable<Product>> GetAllAsync() => await _productRepo.GetAllAsync();

        public async Task<IEnumerable<Product>> GetByUserIdAsync(int userId) =>
            await _productRepo.GetByUserIdAsync(userId);

        public async Task<Product> GetByIdAsync(int id) => await _productRepo.GetByIdAsync(id);
 

        public async Task UpdateProductAsync(Product product)
        {
            _productRepo.Update(product);   // Repository ko update call
            await _productRepo.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product != null)
            {
                // image delete garne
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ImageUrl.TrimStart('/'));

                    if (File.Exists(imagePath))
                    {
                        File.Delete(imagePath);
                    }
                }

                // database bata delete garne
                await _productRepo.DeleteAsync(product);
            }
        }


        public async Task<IEnumerable<Product>> SearchAsync(string keyword, int? categoryId, string country, string district)
        {
            return await _productRepo.SearchAsync(keyword, categoryId, country, district);
        }


    }
    
}
