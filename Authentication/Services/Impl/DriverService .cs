using Authentication.DTOs;
using Authentication.Entity;
using Authentication.Entity.Enums;
using Authentication.Repository;

namespace Authentication.Services.Impl
{
    public class DriverService : IDriverService
    {

        private readonly IDriverRepository _driverRepository;
        private readonly IUserRepository _userRepository;

        public DriverService(IDriverRepository driverRepository, IUserRepository userRepository)
        {
            _driverRepository = driverRepository;
            _userRepository = userRepository;
        }

        public async Task<DriverApplicationResponseDto> ApplyAsync(
            long userId,
            DriverApplicationRequestDto request)
        {
            var existingDriver =
                await _driverRepository.GetByUserIdAsync(userId);

            if (existingDriver != null)
            {
                throw new Exception("Driver application already submitted.");
            }

            var driver = new Driver
            {
                UserId = userId,
                VehicleNumber = request.VehicleNumber,
                LicenseNumber = request.LicenseNumber,
                Status = DriverStatus.Pending
            };

            await _driverRepository.AddAsync(driver);

            await _driverRepository.SaveChangesAsync();

            return new DriverApplicationResponseDto
            {
                DriverId = driver.Id,
                Status = driver.Status,
                Message = "Driver application submitted successfully."
            };
        }

        public async Task<List<PendingDriverDto>> GetPendingDriversAsync()
        {
            var drivers = await _driverRepository.GetPendingDriversAsync();

            return drivers.Select(d => new PendingDriverDto
            {
                DriverId = d.Id,
                UserId = d.UserId,
                UserName = d.User.Name,
                Email = d.User.Email,
                VehicleNumber = d.VehicleNumber,
                LicenseNumber = d.LicenseNumber,
                Status = d.Status
            }).ToList();
        }

        public async Task ApproveDriverAsync(long driverId)
        {
            var driver = await _driverRepository.GetByIdAsync(driverId);
         
            if (driver == null)
                throw new Exception("Driver application not found.");

            if (driver.Status != DriverStatus.Pending)
                throw new Exception("Application already processed.");

            driver.Status = DriverStatus.Approved;

            var userId = driver.UserId;

            var user = await _userRepository.GetByIdAsync(userId);

            user.Roles.Add(new UserRole
            {
                Role = Role.Driver
            }
             );

            await _driverRepository.SaveChangesAsync();


        }

        public async Task RejectDriverAsync(long driverId)
        {
            var driver = await _driverRepository.GetByIdAsync(driverId);

            if (driver == null)
                throw new Exception("Driver application not found.");

            if (driver.Status != DriverStatus.Pending)
                throw new Exception("Application already processed.");

            driver.Status = DriverStatus.Rejected;

            await _driverRepository.SaveChangesAsync();
        }

        public async Task CancelDriverLicenseAsync(long driverId)
        {
            var driver = await _driverRepository.GetByIdAsync(driverId);

            if (driver == null)
                throw new Exception("Driver application not found.");

            if (driver.Status != DriverStatus.Approved)
                throw new Exception("Driver is not approved by Admin.");

            driver.Status = DriverStatus.Cancelled;

            await _driverRepository.SaveChangesAsync();

        }


    }
}
