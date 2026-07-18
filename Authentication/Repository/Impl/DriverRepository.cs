using Authentication.Data;
using Authentication.Entity;
using Authentication.Entity.Enums;
using Microsoft.EntityFrameworkCore;


namespace Authentication.Repository.Impl
{
    public class DriverRepository : IDriverRepository
    {
        private readonly ApplicationDbContext _context;

        public DriverRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Driver?> GetByUserIdAsync(long userId)
        {
            return await _context.Drivers
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task AddAsync(Driver driver)
        {
            await _context.Drivers.AddAsync(driver);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Driver>> GetPendingDriversAsync()
        {
            return await _context.Drivers
                .Include(d => d.User)
                .Where(d => d.Status == DriverStatus.Pending)
                .ToListAsync();
        }

        public async Task<Driver?> GetByIdAsync(long driverId)
        {
            return await _context.Drivers
                .FirstOrDefaultAsync(d => d.Id == driverId);
        }

    }
}
