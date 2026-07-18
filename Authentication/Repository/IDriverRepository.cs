using Authentication.Entity;

namespace Authentication.Repository
{
    public interface IDriverRepository
    {
        Task<Driver?> GetByUserIdAsync(long userId);

        Task AddAsync(Driver driver);

        Task SaveChangesAsync();

        Task<List<Driver>> GetPendingDriversAsync();

        Task<Driver?> GetByIdAsync(long driverId);
    }
}
