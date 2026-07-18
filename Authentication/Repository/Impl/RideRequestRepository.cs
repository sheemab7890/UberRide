using Authentication.Data;
using Authentication.Entity;
using Authentication.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Repository.Impl
{
    public class RideRequestRepository : IRideRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public RideRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // CRUD

        public async Task<RideRequest?> GetByIdAsync(long id)
        {
            return await _context.RideRequests.FindAsync(id);
        }

        public async Task<List<RideRequest>> GetAllAsync()
        {
            return await _context.RideRequests.ToListAsync();
        }

        public async Task AddAsync(RideRequest rideRequest)
        {
            await _context.RideRequests.AddAsync(rideRequest);
        }

        public void Update(RideRequest rideRequest)
        {
            _context.RideRequests.Update(rideRequest);
        }

        public void Delete(RideRequest rideRequest)
        {
            _context.RideRequests.Remove(rideRequest);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        // Custom Methods

        public async Task<List<RideRequest>> GetPendingRequestsAsync(long driverId)
        {
            return await _context.RideRequests
                .Include(r => r.Ride)
                .Where(r =>
                    r.DriverId == driverId &&
                    r.Status == RideRequestStatus.Pending)
                .OrderBy(r => r.RequestedAt)
                .ToListAsync();
        }

        public async Task<RideRequest?> GetPendingRequestAsync(long rideId, long driverId)
        {
            return await _context.RideRequests
                .FirstOrDefaultAsync(r =>
                    r.RideId == rideId &&
                    r.DriverId == driverId &&
                    r.Status == RideRequestStatus.Pending);
        }

        public async Task<List<RideRequest>> GetRideRequestsAsync(long rideId)
        {
            return await _context.RideRequests
                .Where(r => r.RideId == rideId)
                .ToListAsync();
        }
    }
}
