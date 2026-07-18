using Authentication.Client;
using Authentication.DTOs;
using Authentication.Entity;
using Authentication.Entity.Enums;
using Authentication.Repository;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Services.Impl
{
    public class RideService : IRideService
    {
        private readonly IRideRepository _rideRepository;
        private readonly IRideRequestRepository _rideRequestRepository;
        private readonly IOSRMClient _osrmClient;
        private readonly IFareService _fareService;
        private readonly ILocationService _locationService;
        private readonly IDriverRepository _driverRepository;

        public RideService(
            IRideRepository rideRepository,
            IRideRequestRepository rideRequestRepository,
            IOSRMClient osrmClient,
            IFareService fareService,
            ILocationService locationService,
            IDriverRepository driverRepository)
        {
            _rideRepository = rideRepository;
            _rideRequestRepository = rideRequestRepository;
            _osrmClient = osrmClient;
            _fareService = fareService;
            _locationService = locationService;
            _driverRepository = driverRepository;
        }

        public async Task<RideResponseDto> CreateRideAsync(long riderId, RideRequestDto request)
        {
            // Check if rider already has an active ride
            var currentRide = await _rideRepository.GetCurrentRideByRiderAsync(riderId);

            if (currentRide != null)
                throw new Exception("You already have an active ride.");

            // Get route from OSRM
            var route = await _osrmClient.GetRouteAsync(
                request.PickupLatitude,
                request.PickupLongitude,
                request.DropLatitude,
                request.DropLongitude);

            if (route == null)
                throw new Exception("Unable to calculate route.");

            // Calculate fare
            var fare = _fareService.CalculateFare(route.DistanceInKm);

            // Get nearby drivers
            var nearbyDrivers = await _locationService.GetNearbyDriversAsync(
                request.PickupLatitude,
                request.PickupLongitude,
                5);

            if (!nearbyDrivers.Any())
                throw new Exception("No nearby drivers available.");

            // Create Ride aggregate
            var ride = new Ride
            {
                RiderId = riderId,

                PickupLatitude = request.PickupLatitude,
                PickupLongitude = request.PickupLongitude,

                DropLatitude = request.DropLatitude,
                DropLongitude = request.DropLongitude,

                DistanceKm = route.DistanceInKm,
                DurationMinutes = route.DurationInMinutes,

                Fare = fare,

                Status = RideStatus.Searching,

                CreatedAt = DateTime.UtcNow
            };

            // Create RideRequests
            foreach (var driver in nearbyDrivers)
            {
                ride.RideRequests.Add(new RideRequest
                {
                    DriverId = driver.DriverId,

                    Status = RideRequestStatus.Pending,

                    RequestedAt = DateTime.UtcNow
                });
            }

            // Save aggregate
            await _rideRepository.AddAsync(ride);

            await _rideRepository.SaveChangesAsync();

            return new RideResponseDto
            {
                RideId = ride.Id,

                Status = ride.Status,

                Fare = ride.Fare,

                DistanceKm = ride.DistanceKm,

                DurationMinutes = ride.DurationMinutes
            };
        }

        public async Task CancelRideByRiderAsync(long riderId, long rideId)
        {
            var ride = await _rideRepository
                .GetRideByIdAsync(rideId);

            if (ride == null)
                throw new Exception("Ride not found.");

            if (ride.RiderId != riderId)
                throw new Exception("Unauthorized.");

            if (ride.Status != RideStatus.Searching &&
                ride.Status != RideStatus.DriverAssigned)
            {
                throw new Exception("Ride cannot be cancelled.");
            }

            ride.Status = RideStatus.Cancelled;

            ride.CancelledAt = DateTime.UtcNow;

            foreach (var request in ride.RideRequests)
            {
                if (request.Status == RideRequestStatus.Pending)
                {
                    request.Status = RideRequestStatus.Cancelled;

                    request.RespondedAt = DateTime.UtcNow;
                }
            }

            _rideRepository.Update(ride);

            await _rideRepository.SaveChangesAsync();
        }


        public async Task AcceptRideAsync(long userId, long rideId)
        {
            long driverId = await GetDriverIdAsync(userId);

            var ride = await _rideRepository
                .GetRideWithRequestsAsync(rideId);

            if (ride == null)
                throw new Exception("Ride not found.");

            if (ride.Status != RideStatus.Searching)
                throw new Exception("Ride is no longer available.");

            var rideRequest = ride.RideRequests
                .FirstOrDefault(x =>
                    x.DriverId == driverId &&
                    x.Status == RideRequestStatus.Pending);

            if (rideRequest == null)
                throw new Exception("Ride request not found.");

            ride.DriverId = driverId;

            ride.Status = RideStatus.DriverAssigned;

            ride.AcceptedAt = DateTime.UtcNow;

            rideRequest.Status = RideRequestStatus.Accepted;

            rideRequest.RespondedAt = DateTime.UtcNow;

            foreach (var request in ride.RideRequests)
            {
                if (request.DriverId != driverId &&
                    request.Status == RideRequestStatus.Pending)
                {
                    request.Status = RideRequestStatus.Expired;

                    request.RespondedAt = DateTime.UtcNow;
                }
            }

            _rideRepository.Update(ride);

            try
            {
                await _rideRepository.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new Exception("Ride already accepted by another driver.");
            }
        }

        public async Task RejectRideAsync(long userId,long rideId)
        {
            long driverId = await GetDriverIdAsync(userId);

            var rideRequest =
                await _rideRequestRepository
                    .GetPendingRequestAsync(rideId, driverId);

            if (rideRequest == null)
                throw new Exception("Ride request not found.");

            rideRequest.Status = RideRequestStatus.Rejected;

            rideRequest.RespondedAt = DateTime.UtcNow;

            _rideRequestRepository.Update(rideRequest);

            await _rideRequestRepository.SaveChangesAsync();
        }

        public async Task StartRideAsync(long userId, long rideId)
        {
            long driverId = await GetDriverIdAsync(userId);

            var ride = await _rideRepository.GetRideForDriverAsync(rideId, driverId); // tell that the ride with this id belong to the driver 

            if (ride == null)
                throw new Exception("Ride not found.");

            if (ride.Status != RideStatus.DriverAssigned)
                throw new Exception("Ride cannot be started.");

            ride.Status = RideStatus.Started;

            ride.StartedAt = DateTime.UtcNow;

            _rideRepository.Update(ride);

            await _rideRepository.SaveChangesAsync();
        }

        public async Task CompleteRideAsync(long userId, long rideId)
        {
            long driverId = await GetDriverIdAsync(userId);

            var ride = await _rideRepository
                .GetRideForDriverAsync(rideId, driverId);

            if (ride == null)
                throw new Exception("Ride not found.");

            if (ride.Status != RideStatus.Started)
                throw new Exception("Ride cannot be completed.");

            ride.Status = RideStatus.Completed;

            ride.CompletedAt = DateTime.UtcNow;

            _rideRepository.Update(ride);

            await _rideRepository.SaveChangesAsync();
        }

        public async Task CancelRideByDriverAsync(long userId, long rideId)
        {
            long driverId = await GetDriverIdAsync(userId);

            var ride = await _rideRepository
                .GetRideForDriverAsync(rideId, driverId);

            if (ride == null)
                throw new Exception("Ride not found.");

            if (ride.Status != RideStatus.DriverAssigned)
                throw new Exception("Ride cannot be cancelled.");

            ride.Status = RideStatus.Cancelled;

            ride.CancelledAt = DateTime.UtcNow;

            _rideRepository.Update(ride);

            await _rideRepository.SaveChangesAsync();
        }

      
        public async Task<List<PendingRideDto>> GetPendingRideRequestsAsync(long userId)
        {
           long driverId = await GetDriverIdAsync(userId);

            var requests = await _rideRequestRepository
                .GetPendingRequestsAsync(driverId);

            return requests.Select(request => new PendingRideDto
            {
                RideId = request.RideId,

                Fare = request.Ride.Fare,

                PickupLatitude = request.Ride.PickupLatitude,
                PickupLongitude = request.Ride.PickupLongitude,

                DropLatitude = request.Ride.DropLatitude,
                DropLongitude = request.Ride.DropLongitude,

                DistanceKm = request.Ride.DistanceKm,
                DurationMinutes = request.Ride.DurationMinutes,

                RequestedAt = request.RequestedAt
            }).ToList();
        }

        public async Task<long> GetDriverIdAsync(long userId)
        {
            var driver = await _driverRepository.GetByUserIdAsync(userId);

            if (driver == null)
                throw new Exception("Driver not found.");

            return driver.Id;
        }


    }
}
