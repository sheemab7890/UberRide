using Authentication.Entity;

namespace Authentication.Repository
{
    public interface IRideRequestRepository
    {
        // CRUD
        Task<RideRequest?> GetByIdAsync(long id);

        Task<List<RideRequest>> GetAllAsync();

        Task AddAsync(RideRequest rideRequest);

        void Update(RideRequest rideRequest);

        void Delete(RideRequest rideRequest);

        Task SaveChangesAsync();

        // Custom methods
        Task<List<RideRequest>> GetPendingRequestsAsync(long driverId);

        Task<RideRequest?> GetPendingRequestAsync(long rideId, long driverId);

        Task<List<RideRequest>> GetRideRequestsAsync(long rideId);
    }
}
