using Authentication.Entity.Enums;

namespace Authentication.Entity
{
    public class RideRequest
    {
        public long Id { get; set; }

        public long RideId { get; set; }

        public long DriverId { get; set; }

        public RideRequestStatus Status { get; set; }

        public DateTime RequestedAt { get; set; }

        public DateTime? RespondedAt { get; set; }

        // Navigation
        public Ride Ride { get; set; } = null!;

        public User Driver { get; set; } = null!;
    }
}
