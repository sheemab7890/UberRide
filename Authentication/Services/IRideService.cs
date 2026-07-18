using Authentication.DTOs;

namespace Authentication.Services
{
    public interface IRideService
    {
        Task<RideResponseDto> CreateRideAsync(long riderId, RideRequestDto request);

        Task CancelRideByRiderAsync(long riderId, long rideId);

        Task AcceptRideAsync(long userId, long rideId);

        Task RejectRideAsync(long userId, long rideId);

        Task StartRideAsync(long userId, long rideId);

        Task CompleteRideAsync(long userId, long rideId);

        Task CancelRideByDriverAsync(long userId, long rideId);

        Task<List<PendingRideDto>> GetPendingRideRequestsAsync(long userId);
    }
}
