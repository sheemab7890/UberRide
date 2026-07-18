namespace Authentication.Services
{
    public interface IFareService
    {
        decimal CalculateFare(double distanceInKm);
    }
}
