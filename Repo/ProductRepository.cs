using LocalBazar.Data;
using LocalBazar.Entities;
using LocalBazar.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LocalBajar1.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetByUserIdAsync(int userId)
        {
            return await _dbSet.Include(p => p.Category).Where(p => p.UserId == userId).ToListAsync();
        }
        

        public async Task<IEnumerable<Product>> SearchAsync(string keyword, int? categoryId, string country, string district)
        {
            var q = _dbSet.Include(p => p.Category).Include(p => p.User).AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword)) q = q.Where(p => p.Name.Contains(keyword) || p.Description.Contains(keyword));
            if (categoryId.HasValue) q = q.Where(p => p.CategoryId == categoryId.Value);
            if (!string.IsNullOrWhiteSpace(country)) q = q.Where(p => p.User.LocationCountry == country);
            if (!string.IsNullOrWhiteSpace(district)) q = q.Where(p => p.User.LocationDistrict == district);
            
         
            return await q.ToListAsync();
            
            
        }


        //  public async Task<Product> GetByIdAsync(int id)
        //{
          //  return await _dbSet
            //    .Include(p => p.Category)
              //  .Include(p => p.User)
                //.FirstOrDefaultAsync(p => p.Id == id);
        
        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category) // Category load गर्ने
                .Include(p => p.User)     // Owner (User) load गर्ने
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Product product)
        {
            _dbSet.Remove(product);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Product product)
        {
            _dbSet.Update(product);
            await _context.SaveChangesAsync();   // SAVE TO DB

        }
        


    }

    }
