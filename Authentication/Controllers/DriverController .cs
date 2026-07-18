using Authentication.Authentication;
using Authentication.DTOs;
using Authentication.Entity;
using Authentication.Services;
using Authentication.Services.Impl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Authentication.Controllers
{
    [ApiController]
    [Route("api/drivers")]
    public class DriverController : ControllerBase
    {
        private readonly IDriverService _driverService;
        private readonly IJwtService _jwtService;
        private readonly ILocationService _locationService;
        private readonly IRideService _rideService;

        public DriverController(IDriverService driverService, IJwtService jwtService, ILocationService locationService, IRideService rideService)
        {
            _driverService = driverService;
            _jwtService = jwtService;
            _locationService = locationService;
            _rideService = rideService;
        }

        [Authorize(Roles = "Driver")]
        [HttpPost("apply")]
        public async Task<ActionResult<DriverApplicationResponseDto>> Apply(
            DriverApplicationRequestDto request)
        {
            //  string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            long userId = _jwtService.GetUserId(User); // Get current logged in user from bearer token

            var response =
                await _driverService.ApplyAsync(userId, request);

            return Ok(response);
        }

        [Authorize(Roles = "Driver")]
        [HttpPut("online")]
        public async Task<IActionResult> GoOnline(DriverOnlineRequestDTO request)
        {
            long userId = _jwtService.GetUserId(User);

            await _locationService.GoOnlineAsync(request,userId);
            return Ok();
        }

        [Authorize(Roles = "Driver")]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateLocation(DriverLocationUpdateRequestDto request)
        {
            long userId = _jwtService.GetUserId(User);

            await _locationService.UpdateLocationAsync(request, userId);
            return Ok();
        }

        [Authorize(Roles = "Driver")]
        [HttpPut("offline/{driverId:long}")]
        public async Task<IActionResult> GoOffline(long driverId)
        {
            await _locationService.GoOfflineAsync(driverId);
            return Ok();
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingRideRequests()
        {
            long userId = _jwtService.GetUserId(User);

            var rides = await _rideService
                .GetPendingRideRequestsAsync(userId);

            return Ok(rides);
        }

        [HttpPost("{rideId}/accept")]
        public async Task<IActionResult> AcceptRide(long rideId)
        {
            long userId = _jwtService.GetUserId(User);

            await _rideService.AcceptRideAsync(userId, rideId);

            return Ok(new
            {
                Message = "Ride accepted successfully."
            });
        }

        [HttpPost("{rideId}/reject")]
        public async Task<IActionResult> RejectRide(long rideId)
        {
            long userId = _jwtService.GetUserId(User);

            await _rideService.RejectRideAsync(userId, rideId);

            return Ok(new
            {
                Message = "Ride rejected successfully."
            });
        }

        [HttpPost("{rideId}/start")]
        public async Task<IActionResult> StartRide(long rideId)
        {
            long userId = _jwtService.GetUserId(User);

            await _rideService.StartRideAsync(userId, rideId);

            return Ok(new
            {
                Message = "Ride started successfully."
            });
        }

        [HttpPost("{rideId}/complete")]
        public async Task<IActionResult> CompleteRide(long rideId)
        {
            long userId = _jwtService.GetUserId(User);

            await _rideService.CompleteRideAsync(userId, rideId);

            return Ok(new
            {
                Message = "Ride completed successfully."
            });
        }

        [HttpPost("{rideId}/cancel")]
        public async Task<IActionResult> CancelRide(long rideId)
        {
            long userId = _jwtService.GetUserId(User);

            await _rideService.CancelRideByDriverAsync(userId, rideId);

            return Ok(new
            {
                Message = "Ride cancelled successfully."
            });
        }


        //[HttpGet("nearby")]
        //public async Task<IActionResult> GetNearbyDrivers(
        //    [FromQuery] double latitude,
        //    [FromQuery] double longitude,
        //    [FromQuery] double radiusInKm)
        //{
        //    var drivers = await _locationService.GetNearbyDriversAsync(
        //        latitude,
        //        longitude,
        //        radiusInKm);

        //    return Ok(drivers);
        //}
    }
}
