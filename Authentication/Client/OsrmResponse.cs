using System.Text.Json.Serialization;

namespace Authentication.Client
{
    public class OsrmResponse
    {
        [JsonPropertyName("routes")]
        public List<OsrmRoute> Routes { get; set; } = new();
    }
}
