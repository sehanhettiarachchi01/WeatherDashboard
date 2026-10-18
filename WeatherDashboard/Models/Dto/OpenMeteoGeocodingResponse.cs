using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WeatherDashboard.Models.Dto
{
    /// <summary>
    /// Root DTO representing the response from the Open-Meteo Geocoding Search API.
    /// </summary>
    public class OpenMeteoGeocodingResponse
    {
        [JsonPropertyName("results")]
        public List<GeocodingLocationDto>? Results { get; set; }

        [JsonPropertyName("generationtime_ms")]
        public double GenerationTimeMs { get; set; }
    }

    /// <summary>
    /// DTO representing an individual location result from geocoding search.
    /// </summary>
    public class GeocodingLocationDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("elevation")]
        public double? Elevation { get; set; }

        [JsonPropertyName("country_code")]
        public string? CountryCode { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("admin1")]
        public string? Admin1 { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// Formats a clean display name (e.g. "Colombo, Sri Lanka" or "Seattle, Washington, United States").
        /// </summary>
        public string DisplayName
        {
            get
            {
                var parts = new List<string> { Name };
                if (!string.IsNullOrWhiteSpace(Admin1) && !Admin1.Equals(Name, System.StringComparison.OrdinalIgnoreCase))
                {
                    parts.Add(Admin1);
                }
                if (!string.IsNullOrWhiteSpace(Country))
                {
                    parts.Add(Country);
                }
                return string.Join(", ", parts);
            }
        }
    }
}
