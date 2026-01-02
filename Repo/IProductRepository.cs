using LocalBazar.Entities;

namespace LocalBazar.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {

       
            Task<Product> GetByIdAsync(int id);
            Task<IEnumerable<Product>> GetByUserIdAsync(int userId);
            Task<IEnumerable<Product>> SearchAsync(string keyword, int? categoryId, string country, string district);
            Task DeleteAsync(Product product);
            Task UpdateAsync(Product product);
            Task SaveChangesAsync();
        }



    }
