using System;

namespace WeatherDashboard.Models
{
    /// <summary>
    /// Represents the current weather conditions for a specific location.
    /// </summary>
    public class CurrentWeather
    {
        /// <summary>
        /// Display name of the location (e.g. "Colombo, Sri Lanka" or "London, United Kingdom").
        /// </summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Current temperature measured in degrees Celsius.
        /// </summary>
        public double TemperatureCelsius { get; set; }

        /// <summary>
        /// Perceived or apparent "feels like" temperature in degrees Celsius.
        /// </summary>
        public double ApparentTemperatureCelsius { get; set; }

        /// <summary>
        /// Relative humidity percentage (0 - 100%).
        /// </summary>
        public double Humidity { get; set; }

        /// <summary>
        /// Wind speed in kilometers per hour (km/h).
        /// </summary>
        public double WindSpeedKph { get; set; }

        /// <summary>
        /// Current precipitation amount in millimeters (mm).
        /// </summary>
        public double PrecipitationMm { get; set; }

        /// <summary>
        /// Human-readable description of current conditions (e.g., "Clear sky", "Partly cloudy", "Rain").
        /// </summary>
        public string WeatherCondition { get; set; } = "Unknown";

        /// <summary>
        /// Numerical WMO weather code returned by the weather service.
        /// </summary>
        public int WeatherCode { get; set; }

        /// <summary>
        /// Timestamp when the weather observation was recorded.
        /// </summary>
        public DateTime ObservationTime { get; set; }

        /// <summary>
        /// UTC timestamp when this reading was stored in the local SQLite database cache, or null if live.
        /// </summary>
        public DateTime? CachedAt { get; set; }

        /// <summary>
        /// Indicates whether this weather reading was loaded from the offline local database cache.
        /// </summary>
        public bool IsFromCache => CachedAt.HasValue;

        /// <summary>
        /// Helper property returning temperature in Fahrenheit.
        /// </summary>
        public double TemperatureFahrenheit => Math.Round((TemperatureCelsius * 9.0 / 5.0) + 32, 1);

        /// <summary>
        /// Helper property returning apparent temperature in Fahrenheit.
        /// </summary>
        public double ApparentTemperatureFahrenheit => Math.Round((ApparentTemperatureCelsius * 9.0 / 5.0) + 32, 1);
    }
}
