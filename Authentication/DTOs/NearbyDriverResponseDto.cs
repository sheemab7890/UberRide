namespace Authentication.DTOs
{
    public class NearbyDriverResponseDto
    {
        public long DriverId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public double DistanceInKm { get; set; }
    }
}
