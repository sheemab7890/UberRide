using Authentication.DTOs;

namespace Authentication.Services
{
    public interface IDriverService
    {
        Task<DriverApplicationResponseDto> ApplyAsync(
        long userId,
        DriverApplicationRequestDto request);

        Task<List<PendingDriverDto>> GetPendingDriversAsync();

        Task ApproveDriverAsync(long driverId);

        Task RejectDriverAsync(long driverId);

        Task CancelDriverLicenseAsync(long driverId);
    }
}
