using Authentication.Entity.Enums;

namespace Authentication.DTOs
{
    public class CurrentRideDto
    {
        public long RideId { get; set; }

        public RideStatus Status { get; set; }

        public decimal Fare { get; set; }

        public double PickupLatitude { get; set; }

        public double PickupLongitude { get; set; }

        public double DropLatitude { get; set; }

        public double DropLongitude { get; set; }

        public long? DriverId { get; set; }

    }
}
