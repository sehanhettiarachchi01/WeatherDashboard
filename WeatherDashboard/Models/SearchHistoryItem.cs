using System;

namespace WeatherDashboard.Models
{
    /// <summary>
    /// Represents an entry in the user's city search history.
    /// </summary>
    public class SearchHistoryItem
    {
        /// <summary>
        /// Unique database identifier for the search entry.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the searched city or location.
        /// </summary>
        public string LocationName { get; set; } = string.Empty;

        /// <summary>
        /// Geographic latitude of the searched location, if available.
        /// </summary>
        public double? Latitude { get; set; }

        /// <summary>
        /// Geographic longitude of the searched location, if available.
        /// </summary>
        public double? Longitude { get; set; }

        /// <summary>
        /// UTC timestamp when the search was executed.
        /// </summary>
        public DateTime SearchedAt { get; set; }

        /// <summary>
        /// Returns the location name for UI display.
        /// </summary>
        public override string ToString() => LocationName;
    }
}
