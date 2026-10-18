using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using WeatherDashboard.Models;
using WeatherDashboard.Models.Dto;

namespace WeatherDashboard.Services
{
    /// <summary>
    /// Implements weather retrieval and location geocoding via Open-Meteo free public APIs.
    /// Uses HttpClient and System.Text.Json without requiring external SDKs or API keys.
    /// Includes resilient retry handling for transient server overload (HTTP 503 / 429).
    /// </summary>
    public class WeatherService : IWeatherService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly bool _disposeClient;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private const string GeocodingBaseUrl = "https://geocoding-api.open-meteo.com/v1/search";
        private const string ForecastBaseUrl = "https://api.open-meteo.com/v1/forecast";

        /// <summary>
        /// Initializes a new instance of WeatherService with an optional injected HttpClient.
        /// </summary>
        /// <param name="httpClient">Optional external HttpClient instance. If null, a managed client is created.</param>
        public WeatherService(HttpClient? httpClient = null)
        {
            if (httpClient != null)
            {
                _httpClient = httpClient;
                _disposeClient = false;
            }
            else
            {
                _httpClient = new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(15)
                };
                _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherDashboardApp/1.0 (.NET 8 Windows Forms)");
                _disposeClient = true;
            }
        }

        /// <summary>
        /// Searches for matching locations using the Open-Meteo Geocoding API.
        /// </summary>
        public async Task<List<GeocodingLocationDto>> SearchLocationsAsync(string query, int maxResults = 5, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<GeocodingLocationDto>();
            }

            if (maxResults <= 0) maxResults = 5;

            var encodedQuery = Uri.EscapeDataString(query.Trim());
            var requestUri = $"{GeocodingBaseUrl}?name={encodedQuery}&count={maxResults}&language=en&format=json";

            try
            {
                using var response = await SendWithRetryAsync(requestUri, cancellationToken).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                    throw new HttpRequestException(
                        $"Open-Meteo Geocoding API returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase}): {errorBody}",
                        null,
                        response.StatusCode);
                }

                await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                var geocodingResponse = await JsonSerializer.DeserializeAsync<OpenMeteoGeocodingResponse>(contentStream, JsonOptions, cancellationToken).ConfigureAwait(false);

                return geocodingResponse?.Results ?? new List<GeocodingLocationDto>();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to search locations for '{query}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Fetches the current weather and 7-day daily forecast for specific coordinates.
        /// </summary>
        public async Task<WeatherReport> GetWeatherByCoordinatesAsync(double latitude, double longitude, string locationName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(locationName))
            {
                locationName = $"{latitude:F2}, {longitude:F2}";
            }

            var latStr = latitude.ToString(CultureInfo.InvariantCulture);
            var lonStr = longitude.ToString(CultureInfo.InvariantCulture);

            var requestUri = $"{ForecastBaseUrl}?latitude={latStr}&longitude={lonStr}&current=temperature_2m,relative_humidity_2m,apparent_temperature," +
                $"precipitation,weather_code,wind_speed_10m&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_sum&timezone=auto&wind_speed_unit=kmh";

            try
            {
                using var response = await SendWithRetryAsync(requestUri, cancellationToken).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                    throw new HttpRequestException(
                        $"Open-Meteo Forecast API returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase}): {errorBody}",
                        null,
                        response.StatusCode);
                }

                await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                var forecastResponse = await JsonSerializer.DeserializeAsync<OpenMeteoForecastResponse>(contentStream, JsonOptions, cancellationToken).ConfigureAwait(false);

                if (forecastResponse == null)
                {
                    throw new InvalidOperationException("Failed to deserialize Open-Meteo weather forecast response.");
                }

                if (forecastResponse.Current == null)
                {
                    throw new InvalidOperationException($"Open-Meteo response did not contain current weather observations for '{locationName}'.");
                }

                return MapToWeatherReport(forecastResponse, locationName);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to fetch weather for '{locationName}' ({latStr}, {lonStr}): {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Resolves city coordinates and returns current weather and 7-day daily forecast.
        /// </summary>
        public async Task<WeatherReport> GetWeatherByCityAsync(string cityName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(cityName))
            {
                throw new ArgumentException("City name cannot be null or empty.", nameof(cityName));
            }

            var candidates = await SearchLocationsAsync(cityName, 1, cancellationToken).ConfigureAwait(false);

            if (candidates.Count == 0)
            {
                throw new KeyNotFoundException($"No geographical coordinates found for location '{cityName}'. Please verify the spelling and try again.");
            }

            var topMatch = candidates[0];
            return await GetWeatherByCoordinatesAsync(topMatch.Latitude, topMatch.Longitude, topMatch.DisplayName, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Sends an HTTP GET request with a bounded exponential backoff and jitter retry policy
        /// for transient server overloads (HTTP 503, 429, 502, 504).
        /// Respects 'Retry-After' header when provided, honors cancellation tokens,
        /// and returns immediately for permanent errors (e.g. 400, 404).
        /// </summary>
        private async Task<HttpResponseMessage> SendWithRetryAsync(string requestUri, CancellationToken cancellationToken)
        {
            const int maxRetries = 3;
            const int baseDelayMs = 600;

            for (var attempt = 0; attempt <= maxRetries; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                HttpResponseMessage? response = null;
                try
                {
                    response = await _httpClient.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);

                    var statusCode = (int)response.StatusCode;
                    var isTransient = statusCode == 503 || statusCode == 429 || statusCode == 502 || statusCode == 504;

                    // If successful, or permanent error (400, 404), or exhausted retries, return
                    if (response.IsSuccessStatusCode || !isTransient || attempt == maxRetries)
                    {
                        return response;
                    }

                    var delay = CalculateRetryDelay(response, attempt, baseDelayMs);
                    response.Dispose();
                    await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                }
                catch (HttpRequestException) when (attempt < maxRetries)
                {
                    response?.Dispose();
                    var delay = TimeSpan.FromMilliseconds((baseDelayMs * Math.Pow(2, attempt)) + Random.Shared.Next(100, 300));
                    await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                }
            }

            throw new InvalidOperationException("Failed to complete request after retry attempts.");
        }

        /// <summary>
        /// Computes the wait duration before the next retry attempt using Retry-After header or exponential backoff with jitter.
        /// </summary>
        private static TimeSpan CalculateRetryDelay(HttpResponseMessage response, int attempt, int baseDelayMs)
        {
            if (response.Headers.RetryAfter != null)
            {
                if (response.Headers.RetryAfter.Delta.HasValue)
                {
                    var delta = response.Headers.RetryAfter.Delta.Value;
                    if (delta > TimeSpan.Zero && delta <= TimeSpan.FromSeconds(10))
                    {
                        return delta + TimeSpan.FromMilliseconds(Random.Shared.Next(50, 200));
                    }
                }
                else if (response.Headers.RetryAfter.Date.HasValue)
                {
                    var dateDelta = response.Headers.RetryAfter.Date.Value - DateTimeOffset.UtcNow;
                    if (dateDelta > TimeSpan.Zero && dateDelta <= TimeSpan.FromSeconds(10))
                    {
                        return dateDelta + TimeSpan.FromMilliseconds(Random.Shared.Next(50, 200));
                    }
                }
            }

            // Exponential backoff: base * 2^attempt + random jitter (100-350ms)
            var exponentialMs = baseDelayMs * Math.Pow(2, attempt);
            var jitterMs = Random.Shared.Next(100, 350);
            var totalMs = Math.Min(exponentialMs + jitterMs, 6000); // Capped at 6 seconds
            return TimeSpan.FromMilliseconds(totalMs);
        }

        /// <summary>
        /// Maps raw API DTOs to the clean application domain models.
        /// </summary>
        private static WeatherReport MapToWeatherReport(OpenMeteoForecastResponse dto, string locationName)
        {
            var currentDto = dto.Current!;

            var observationTime = DateTime.TryParse(currentDto.Time, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedObsTime)
                ? parsedObsTime
                : DateTime.UtcNow;

            var report = new WeatherReport
            {
                Current = new CurrentWeather
                {
                    Location = locationName,
                    TemperatureCelsius = currentDto.Temperature2m,
                    ApparentTemperatureCelsius = currentDto.ApparentTemperature,
                    Humidity = currentDto.RelativeHumidity2m,
                    WindSpeedKph = currentDto.WindSpeed10m,
                    PrecipitationMm = currentDto.Precipitation,
                    WeatherCode = currentDto.WeatherCode,
                    WeatherCondition = WeatherConditionHelper.GetDescription(currentDto.WeatherCode),
                    ObservationTime = observationTime
                }
            };

            if (dto.Daily?.Time != null)
            {
                var dailyTimes = dto.Daily.Time;
                var count = dailyTimes.Count;

                for (var i = 0; i < count; i++)
                {
                    var date = DateTime.TryParse(dailyTimes[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                        ? d
                        : DateTime.Today.AddDays(i);

                    var code = (dto.Daily.WeatherCode != null && i < dto.Daily.WeatherCode.Count)
                        ? dto.Daily.WeatherCode[i]
                        : 0;

                    var minTemp = (dto.Daily.Temperature2mMin != null && i < dto.Daily.Temperature2mMin.Count)
                        ? dto.Daily.Temperature2mMin[i]
                        : 0.0;

                    var maxTemp = (dto.Daily.Temperature2mMax != null && i < dto.Daily.Temperature2mMax.Count)
                        ? dto.Daily.Temperature2mMax[i]
                        : 0.0;

                    var precip = (dto.Daily.PrecipitationSum != null && i < dto.Daily.PrecipitationSum.Count)
                        ? dto.Daily.PrecipitationSum[i]
                        : 0.0;

                    report.Forecast.Add(new DailyForecast
                    {
                        Date = date,
                        MinTemperatureCelsius = minTemp,
                        MaxTemperatureCelsius = maxTemp,
                        PrecipitationMm = precip,
                        WeatherCode = code,
                        WeatherCondition = WeatherConditionHelper.GetDescription(code)
                    });
                }
            }

            return report;
        }

        /// <summary>
        /// Disposes internal HttpClient resources if created by this instance.
        /// </summary>
        public void Dispose()
        {
            if (_disposeClient)
            {
                _httpClient.Dispose();
            }
        }
    }
}
