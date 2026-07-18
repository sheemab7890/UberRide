using Authentication.Entity.Enums;

namespace Authentication.DTOs
{
    public class RideHistoryDto
    {
        public long RideId { get; set; }

        public RideStatus Status { get; set; }

        public decimal Fare { get; set; }

        public double DistanceKm { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
