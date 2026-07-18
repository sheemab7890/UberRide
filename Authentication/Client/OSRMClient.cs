namespace Authentication.Client
{
    public class OSRMClient : IOSRMClient
    {
        private readonly HttpClient _httpClient;

        public OSRMClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

       public async Task<RouteResponse> GetRouteAsync(
                                                      double pickupLatitude,
                                                      double pickupLongitude,
                                                      double destinationLatitude,
                                                      double destinationLongitude)
        {
            var url =
                $"route/v1/driving/" +
                $"{pickupLongitude},{pickupLatitude};" +
                $"{destinationLongitude},{destinationLatitude}" +
                "?overview=false";

            var response =
                await _httpClient.GetFromJsonAsync<OsrmResponse>(url);

            if (response == null || response.Routes.Count == 0)
            {
                throw new Exception("No route found.");
            }

            var route = response!.Routes.First();

            return new RouteResponse
            {
                DistanceInKm = Math.Round(route.Distance / 1000, 1),
                DurationInMinutes = Math.Round(route.Duration / 60, 2)
            };
        }
    }
}
