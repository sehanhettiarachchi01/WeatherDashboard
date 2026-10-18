using System.Collections.Generic;

namespace WeatherDashboard.Models
{
    /// <summary>
    /// Bundles current weather observations and multi-day forecasts for a location.
    /// </summary>
    public class WeatherReport
    {
        /// <summary>
        /// Current weather observation.
        /// </summary>
        public CurrentWeather Current { get; set; } = new();

        /// <summary>
        /// List of daily weather forecasts.
        /// </summary>
        public List<DailyForecast> Forecast { get; set; } = new();

        /// <summary>
        /// Name of the location for the weather report.
        /// </summary>
        public string LocationName { get; set; } = string.Empty;

        /// <summary>
        /// Latitude of the location.
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude of the location.
        /// </summary>
        public double Longitude { get; set; }
    }
}
