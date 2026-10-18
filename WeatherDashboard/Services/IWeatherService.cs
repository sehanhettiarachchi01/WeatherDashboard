using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WeatherDashboard.Models;
using WeatherDashboard.Models.Dto;

namespace WeatherDashboard.Services
{
    /// <summary>
    /// Service contract for querying location coordinates and fetching live weather and forecast data from Open-Meteo.
    /// </summary>
    public interface IWeatherService
    {
        /// <summary>
        /// Searches for locations matching the specified query string via the Open-Meteo Geocoding API.
        /// </summary>
        /// <param name="query">City or place name to search for.</param>
        /// <param name="maxResults">Maximum number of candidate locations to return (default is 5).</param>
        /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
        /// <returns>A list of matching geographical locations.</returns>
        Task<List<GeocodingLocationDto>> SearchLocationsAsync(string query, int maxResults = 5, CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetches the current weather and 7-day daily forecast for specified geographic coordinates.
        /// </summary>
        /// <param name="latitude">Latitude in decimal degrees.</param>
        /// <param name="longitude">Longitude in decimal degrees.</param>
        /// <param name="locationName">Display name of the location.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
        /// <returns>A combined WeatherReport containing current weather and daily forecasts.</returns>
        Task<WeatherReport> GetWeatherByCoordinatesAsync(double latitude, double longitude, string locationName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Resolves coordinates for a city name and fetches its current weather and 7-day daily forecast.
        /// </summary>
        /// <param name="cityName">City name to resolve and fetch weather for.</param>
        /// <param name="cancellationToken">Cancellation token to cancel the request.</param>
        /// <returns>A combined WeatherReport containing current weather and daily forecasts.</returns>
        Task<WeatherReport> GetWeatherByCityAsync(string cityName, CancellationToken cancellationToken = default);
    }
}
