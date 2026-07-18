using Authentication.DTOs;

namespace Authentication.Services
{
    public interface ILocationService
    {
        Task GoOnlineAsync(DriverOnlineRequestDTO request, long driverId);

        Task UpdateLocationAsync(DriverLocationUpdateRequestDto request, long driverId);

        Task GoOfflineAsync(long driverId);

        Task<List<NearbyDriverResponseDto>> GetNearbyDriversAsync(
            double latitude,
            double longitude,
            double radiusInKm);
    }
}
