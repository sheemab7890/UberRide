using Authentication.Entity.Enums;

namespace Authentication.DTOs
{
    public class DriverApplicationResponseDto
    {
        public long DriverId { get; set; }

        public DriverStatus Status { get; set; } 

        public string Message { get; set; } = string.Empty;
    }
}
