namespace Authentication.Services.Impl
{
    public class FareService : IFareService
    {
        private const decimal BaseFare = 40;

        private const decimal PerKmRate = 12;

        public decimal CalculateFare(double distanceInKm)
        {
            return BaseFare + ((decimal)distanceInKm * PerKmRate);
        }

    }
}
