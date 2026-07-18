using Authentication.Entity.Enums;

namespace Authentication.DTOs
{
    public class RideResponseDto
    {
        public long RideId { get; set; }

        public RideStatus Status { get; set; }

        public decimal Fare { get; set; }

        public double DistanceKm { get; set; }

        public double DurationMinutes { get; set; }
    }
}
