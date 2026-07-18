using Authentication.Data;
using Authentication.Entity;
using Authentication.Entity.Enums;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Authentication.Repository.Impl
{
    public class RideRepository : IRideRepository
    {
        private readonly ApplicationDbContext _context;

        public RideRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // CRUD

        public async Task<Ride?> GetByIdAsync(long id)
        {
            return await _context.Rides.FindAsync(id);
        }

        public async Task<List<Ride>> GetAllAsync()
        {
            return await _context.Rides.ToListAsync();
        }

        public async Task AddAsync(Ride ride)
        {
            await _context.Rides.AddAsync(ride);
        }

        public void Update(Ride ride)
        {
            _context.Rides.Update(ride);
        }

        public void Delete(Ride ride)
        {
            _context.Rides.Remove(ride);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        // Custom Methods

        public async Task<Ride?> GetRideByIdAsync(long rideId)
        {
            return await _context.Rides
                .Include(x => x.RideRequests)
                .FirstOrDefaultAsync(x => x.Id == rideId);
        }
        public async Task<Ride?> GetRideForDriverAsync(long rideId, long driverId)
        {
            return await _context.Rides
                .FirstOrDefaultAsync(x =>
                    x.Id == rideId &&
                    x.DriverId == driverId);
        }
        public async Task<Ride?> GetRideWithRequestsAsync(long rideId)
        {
            return await _context.Rides
                .Include(r => r.RideRequests)
                .FirstOrDefaultAsync(r => r.Id == rideId);
        }

        public async Task<Ride?> GetCurrentRideByRiderAsync(long riderId)  // return the current ride for a rider if it exists.
        {
            return await _context.Rides
                .Include(r => r.Driver)
                .FirstOrDefaultAsync(r =>
                    r.RiderId == riderId &&
                    (r.Status == RideStatus.Searching ||
                     r.Status == RideStatus.DriverAssigned ||
                     r.Status == RideStatus.Started));
        }

        public async Task<Ride?> GetCurrentRideByDriverAsync(long driverId)  // return the current ride for a driver if it exists.
        {
            return await _context.Rides
                .Include(r => r.Rider)
                .FirstOrDefaultAsync(r =>
                    r.DriverId == driverId &&
                    (r.Status == RideStatus.DriverAssigned ||
                     r.Status == RideStatus.Started));
        }

        public async Task<List<Ride>> GetRideHistoryByRiderAsync(long riderId)
        {
            return await _context.Rides
                .Include(r => r.Driver)
                .Where(r => r.RiderId == riderId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Ride>> GetRideHistoryByDriverAsync(long driverId)
        {
            return await _context.Rides
                .Include(r => r.Rider)
                .Where(r => r.DriverId == driverId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}
