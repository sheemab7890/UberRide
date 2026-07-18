using Authentication.Entity.Enums;

namespace Authentication.DTOs
{
    public class PendingDriverDto
    {
        public long DriverId { get; set; }

        public long UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string VehicleNumber { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public DriverStatus Status { get; set; }
    }
}
