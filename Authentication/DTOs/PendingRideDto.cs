namespace Authentication.DTOs
{
    public class PendingRideDto
    {
        public long RideId { get; set; }

        public decimal Fare { get; set; }

        public double PickupLatitude { get; set; }

        public double PickupLongitude { get; set; }

        public double DropLatitude { get; set; }

        public double DropLongitude { get; set; }

        public double DistanceKm { get; set; }

        public double DurationMinutes { get; set; }

        public DateTime RequestedAt { get; set; }
    }
}
