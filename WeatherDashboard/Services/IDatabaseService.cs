using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WeatherDashboard.Models;

namespace WeatherDashboard.Services
{
    /// <summary>
    /// Contract for database operations providing persistence for search history and cached weather.
    /// </summary>
    public interface IDatabaseService
    {
        Task InitializeDatabaseAsync();

        /// <param name="locationName">The name of the searched city or location.</param>
        /// <param name="latitude">Optional latitude coordinates.</param>
        /// <param name="longitude">Optional longitude coordinates.</param>
        Task SaveSearchAsync(string locationName, double? latitude = null, double? longitude = null);

        /// <param name="limit">Maximum number of records to return.</param>
        /// <returns>List of recent search history items.</returns>
        Task<List<SearchHistoryItem>> GetRecentSearchesAsync(int limit = 10);


        Task ClearSearchHistoryAsync();

        /// <param name="weather">The current weather data to cache.</param>
        Task SaveCachedWeatherAsync(CurrentWeather weather);


        /// <param name="locationName">The name of the location.</param>
        /// <param name="maxAge">Optional maximum allowable age for the cached reading.</param>
        /// <returns>The cached CurrentWeather, or null if missing or expired.</returns>
        Task<CurrentWeather?> GetCachedWeatherAsync(string locationName, TimeSpan? maxAge = null);
    }
}
