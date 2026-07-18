using Authentication.Constant;
using Authentication.DTOs;
using Authentication.Repository;
using StackExchange.Redis;


namespace Authentication.Services.Impl
{
    public class LocationService : ILocationService
    {
        private readonly IDatabase _database;  // IDatabase → Used to perform operations on Redis.
        private readonly ILogger<LocationService> _logger;
        private readonly IDriverRepository _driverRepository;

        public LocationService(
            IConnectionMultiplexer redis,  // IConnectionMultiplexer → Manages the connection (like a connection pool). and Redis Server → Stores the actual data.
            ILogger<LocationService> logger, IDriverRepository driverRepository)
        {
            _database = redis.GetDatabase();
            _logger = logger;
            _driverRepository = driverRepository;
        }

        public async Task GoOnlineAsync(DriverOnlineRequestDTO request, long driverId)
        {
            var driver = await _driverRepository.GetByUserIdAsync(driverId);
            if(driver == null)
            {
                throw new Exception("Driver not found.");
            }
            await _database.GeoAddAsync(
                RedisKeys.DriverLocations,
                request.Longitude,
                request.Latitude,
                driverId.ToString());

            _logger.LogInformation(
                "Driver {DriverId} is online at ({Latitude},{Longitude})",
                driverId,
                request.Latitude,
                request.Longitude);
        }

        public async Task UpdateLocationAsync(DriverLocationUpdateRequestDto request, long driverId)
        {
            var driver = await _driverRepository.GetByUserIdAsync(driverId);
            if (driver == null)
            {
                throw new Exception("Driver not found.");
            }

            _logger.LogInformation(
                "Updating location of Driver {DriverId}",
                driverId);

            await _database.GeoAddAsync(
                RedisKeys.DriverLocations,
                request.Longitude,
                request.Latitude,
                driverId.ToString());
        }

        public async Task GoOfflineAsync(long driverId)
        {
            var driver = await _driverRepository.GetByUserIdAsync(driverId);
            if (driver == null)
            {
                throw new Exception("Driver not found.");
            }

            _logger.LogInformation(
                "Removing Driver {DriverId} from Redis",
                driverId);

            await _database.SortedSetRemoveAsync(
                RedisKeys.DriverLocations,
                driverId.ToString());
        }

        public async Task<List<NearbyDriverResponseDto>> GetNearbyDriversAsync(
            double latitude,
            double longitude,
            double radiusInKm)
        {
            _logger.LogInformation(
                "Searching nearby drivers within {Radius} km",
                radiusInKm);

            var result = await _database.GeoSearchAsync(
            RedisKeys.DriverLocations,
            longitude,
            latitude,
            new GeoSearchCircle(radiusInKm, GeoUnit.Kilometers),
            count: 5,
            order: Order.Ascending,
            options: GeoRadiusOptions.WithCoordinates | GeoRadiusOptions.WithDistance
            );

            return result
                .Select(driver => new NearbyDriverResponseDto
                {
                    DriverId = long.Parse(driver.Member!),  // ! removes the compiler warning for null 
                    Latitude = driver.Position!.Value.Latitude,
                    Longitude = driver.Position.Value.Longitude,
                    DistanceInKm = driver.Distance!.Value
                })
                .ToList();

        }

        
    }
}
