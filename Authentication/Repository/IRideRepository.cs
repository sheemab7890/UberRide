using Authentication.Entity;

namespace Authentication.Repository
{
    public interface IRideRepository
    {
        // CRUD
        Task<Ride?> GetByIdAsync(long id);

        Task<List<Ride>> GetAllAsync();

        Task AddAsync(Ride ride);

        void Update(Ride ride);

        void Delete(Ride ride);

        Task SaveChangesAsync();

        // Custom methods

        Task<Ride?> GetRideByIdAsync(long rideId);
        Task<Ride?> GetRideWithRequestsAsync(long rideId);

        Task<Ride?> GetCurrentRideByRiderAsync(long riderId);

        Task<Ride?> GetCurrentRideByDriverAsync(long driverId);

        Task<List<Ride>> GetRideHistoryByRiderAsync(long riderId);

        Task<List<Ride>> GetRideHistoryByDriverAsync(long driverId);

        Task<Ride?> GetRideForDriverAsync(long rideId, long driverId);
    }
}
