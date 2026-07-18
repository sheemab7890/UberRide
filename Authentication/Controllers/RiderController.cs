using Authentication.Authentication;
using Authentication.DTOs;
using Authentication.Services;
using Authentication.Services.Impl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Authentication.Controllers
{
    [ApiController]
    [Route("api/rider")]
    [Authorize(Roles = "Rider")]
    public class RiderController : ControllerBase
    {
        private readonly IRideService _rideService;
        private readonly IJwtService _jwtService;
        public RiderController(IRideService rideService, IJwtService jwtService)
        {
            _rideService = rideService;
            _jwtService = jwtService;
        }

        [HttpPost("request")]
        public async Task<ActionResult<RideResponseDto>> CreateRide([FromBody] RideRequestDto request)
        {
            try
            {
                long riderId = _jwtService.GetUserId(User);

                var response = await _rideService.CreateRideAsync(riderId, request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{rideId}/cancel")]
        public async Task<IActionResult> CancelRide(long rideId)
        {
            long riderId = _jwtService.GetUserId(User);

            await _rideService.CancelRideByRiderAsync(riderId, rideId);

            return Ok(new
            {
                Message = "Ride cancelled successfully."
            });
        }

    }
}
