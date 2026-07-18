using Authentication.Authentication;
using Authentication.Client;
using Authentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    [ApiController]
    [Route("api/admin/drivers")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IDriverService _driverService;


        public AdminController(IDriverService driverService)
        {
            _driverService = driverService;
           
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingDrivers()
        {
            var drivers = await _driverService.GetPendingDriversAsync();

            return Ok(drivers);
        }

        [HttpPut("{driverId}/approve")]
        public async Task<IActionResult> ApproveDriver(long driverId)
        {

            await _driverService.ApproveDriverAsync(driverId);

            return Ok(new
            {
                Message = "Driver approved successfully."
            });
        }

        [HttpPut("{driverId}/reject")]
        public async Task<IActionResult> RejectDriver(long driverId)
        {
           
            await _driverService.RejectDriverAsync(driverId);

            return Ok(new
            {
                Message = "Driver rejected successfully."
            });
        }

        [HttpDelete("{driverId}/suspend")]
        public async Task<IActionResult> CancelDriver(long driverId)
        {
            await _driverService.CancelDriverLicenseAsync(driverId);
            return Ok(new
            {
                Message = "Driver suspend successfully."
            });
        }

       
    }
}
