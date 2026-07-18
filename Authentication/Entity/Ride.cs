using Authentication.Entity.Enums;

namespace Authentication.Entity
{
    // This represents the actual ride.
    public class Ride
    {
        public long Id { get; set; }

        public long RiderId { get; set; }

        public long? DriverId { get; set; }

        public double PickupLatitude { get; set; }

        public double PickupLongitude { get; set; }

        public double DropLatitude { get; set; }

        public double DropLongitude { get; set; }

        public double DistanceKm { get; set; }

        public double DurationMinutes { get; set; }

        public decimal Fare { get; set; }

        public RideStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? AcceptedAt { get; set; }

        public DateTime? StartedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public DateTime? CancelledAt { get; set; }

        public byte[] RowVersion { get; set; } = default!;

        public User Rider { get; set; } = null!;

        public User? Driver { get; set; }
        public ICollection<RideRequest> RideRequests { get; set; } = new List<RideRequest>();
    }
}
