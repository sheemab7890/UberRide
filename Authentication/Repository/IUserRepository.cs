using Authentication.Entity;

namespace Authentication.Repository
{
    public interface IUserRepository
    {

        Task<User?> GetByIdAsync(long id);

        Task<User?> GetByEmailAsync(string email);

        Task<bool> ExistsAsync(string email);

        Task<User> CreateAsync(User user);

        Task<User> UpdateAsync(User user);

        Task DeleteAsync(User user);

    }
}
