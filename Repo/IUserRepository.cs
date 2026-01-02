using LocalBazar.Entities;

namespace LocalBazar.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByUsernameOrEmailAsync(string usernameOrEmail);
        Task<User> GetByEmailAsync(string email);
    }
}