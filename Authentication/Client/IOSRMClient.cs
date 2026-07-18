
namespace Authentication.Client
{
    public interface IOSRMClient
    {
       Task<RouteResponse> GetRouteAsync(
                                         double pickupLatitude,
                                         double pickupLongitude,
                                         double destinationLatitude,
                                         double destinationLongitude);
    }
}
