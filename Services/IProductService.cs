using LocalBazar.Entities;
using LocalBazar.Models.ViewModels;

namespace LocalBazar.Services
{
    public interface IProductService
    {
        
        Task AddProductAsync(AddProductViewModel model, int userId);
        Task<IEnumerable<LocalBazar.Entities.Product>> GetAllAsync();
        Task<IEnumerable<LocalBazar.Entities.Product>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Product>> SearchAsync(string keyword, int? categoryId, string country, string district);


        Task<LocalBazar.Entities.Product> GetByIdAsync(int id);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }
}