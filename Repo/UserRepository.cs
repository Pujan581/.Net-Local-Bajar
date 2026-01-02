using LocalBazar.Data;
using LocalBazar.Entities;
using Microsoft.EntityFrameworkCore;

namespace LocalBazar.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<User> GetByUsernameOrEmailAsync(string usernameOrEmail)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Username == usernameOrEmail || u.Email == usernameOrEmail);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}