using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using WeatherDashboard.Models;

namespace WeatherDashboard.Services
{
    /// <summary>
    /// SQLite database service implementing persistence for search history and cached weather data.
    /// Utilizes Microsoft.Data.Sqlite with asynchronous, parameterized queries.
    /// </summary>
    public class DatabaseService : IDatabaseService
    {
        private readonly string _databasePath;
        private readonly string _connectionString;

        /// <summary>
        /// Gets the absolute filesystem path to the SQLite database file.
        /// </summary>
        public string DatabasePath => _databasePath;

        /// <summary>
        /// Initializes a new instance of DatabaseService.
        /// Defaults to storing the database in %LocalAppData%\WeatherDashboard\weather_dashboard.db.
        /// </summary>
        /// <param name="customDbPath">Optional path for custom or testing database locations.</param>
        public DatabaseService(string? customDbPath = null)
        {
            _databasePath = customDbPath ?? GetDefaultDatabasePath();

            var directory = Path.GetDirectoryName(_databasePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = _databasePath,
                Mode = SqliteOpenMode.ReadWriteCreate
            };

            _connectionString = builder.ToString();
        }

        /// <summary>
        /// Computes the default database location in the user's LocalApplicationData folder.
        /// </summary>
        public static string GetDefaultDatabasePath()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var folder = Path.Combine(appData, "WeatherDashboard");
            return Path.Combine(folder, "weather_dashboard.db");
        }

        /// <summary>
        /// Initializes the database and creates the SearchHistory and CachedWeather tables if they do not exist.
        /// </summary>
        public async Task InitializeDatabaseAsync()
        {
            try
            {
                await using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string createTablesSql = @"
                    CREATE TABLE IF NOT EXISTS SearchHistory (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        location_name TEXT NOT NULL,
                        latitude REAL NULL,
                        longitude REAL NULL,
                        searched_at TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS CachedWeather (
                        location_key TEXT PRIMARY KEY,
                        location_name TEXT NOT NULL,
                        temperature_c REAL NOT NULL,
                        apparent_temperature_c REAL NOT NULL,
                        humidity REAL NOT NULL,
                        wind_speed_kph REAL NOT NULL,
                        precipitation_mm REAL NOT NULL,
                        weather_condition TEXT NOT NULL,
                        weather_code INTEGER NOT NULL,
                        observation_time TEXT NOT NULL,
                        cached_at TEXT NOT NULL
                    );

                    CREATE INDEX IF NOT EXISTS idx_searchhistory_searched_at 
                    ON SearchHistory (id DESC);
                ";

                await using var command = connection.CreateCommand();
                command.CommandText = createTablesSql;
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to initialize database at '{_databasePath}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Saves a city search entry into SearchHistory.
        /// </summary>
        public async Task SaveSearchAsync(string locationName, double? latitude = null, double? longitude = null)
        {
            if (string.IsNullOrWhiteSpace(locationName))
                throw new ArgumentException("Location name cannot be null or whitespace.", nameof(locationName));

            try
            {
                await using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string insertSql = @"
                    INSERT INTO SearchHistory (location_name, latitude, longitude, searched_at)
                    VALUES (@locationName, @latitude, @longitude, @searchedAt);
                ";

                await using var command = connection.CreateCommand();
                command.CommandText = insertSql;
                command.Parameters.AddWithValue("@locationName", locationName.Trim());
                command.Parameters.AddWithValue("@latitude", (object?)latitude ?? DBNull.Value);
                command.Parameters.AddWithValue("@longitude", (object?)longitude ?? DBNull.Value);
                command.Parameters.AddWithValue("@searchedAt", DateTime.UtcNow.ToString("o"));

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save search history for '{locationName}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieves recent searches ordered newest first.
        /// </summary>
        public async Task<List<SearchHistoryItem>> GetRecentSearchesAsync(int limit = 10)
        {
            if (limit <= 0) limit = 10;

            var items = new List<SearchHistoryItem>();

            try
            {
                await using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string selectSql = @"
                    SELECT id, location_name, latitude, longitude, searched_at
                    FROM SearchHistory
                    ORDER BY id DESC
                    LIMIT @limit;
                ";

                await using var command = connection.CreateCommand();
                command.CommandText = selectSql;
                command.Parameters.AddWithValue("@limit", limit);

                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    items.Add(new SearchHistoryItem
                    {
                        Id = reader.GetInt32(0),
                        LocationName = reader.GetString(1),
                        Latitude = reader.IsDBNull(2) ? null : reader.GetDouble(2),
                        Longitude = reader.IsDBNull(3) ? null : reader.GetDouble(3),
                        SearchedAt = DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
                    });
                }

                return items;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve recent searches: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Deletes all search history records.
        /// </summary>
        public async Task ClearSearchHistoryAsync()
        {
            try
            {
                await using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string deleteSql = "DELETE FROM SearchHistory;";

                await using var command = connection.CreateCommand();
                command.CommandText = deleteSql;
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to clear search history: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Upserts a current weather reading into the CachedWeather table.
        /// </summary>
        public async Task SaveCachedWeatherAsync(CurrentWeather weather)
        {
            if (weather == null)
                throw new ArgumentNullException(nameof(weather));

            if (string.IsNullOrWhiteSpace(weather.Location))
                throw new ArgumentException("Weather location must not be empty.", nameof(weather));

            try
            {
                var locationKey = weather.Location.Trim().ToLowerInvariant();

                await using var connection = new SqliteConnection(_connectionString);
                await connection.OpenAsync();

                const string upsertSql = @"
                    INSERT INTO CachedWeather (
                        location_key, location_name, temperature_c, apparent_temperature_c,
                        humidity, wind_speed_kph, precipitation_mm, weather_condition,
                        weather_code, observation_time, cached_at
                    )
                    VALUES (
                        @locationKey, @locationName, @tempC, @appTempC,
                        @humidity, @windKph, @precipMm, @condition,
                        @weatherCode, @obsTime, @cachedAt
                    )
                    ON CONFLICT(location_key) DO UPDATE SET
                        location_name = excluded.location_name,
                        temperature_c = excluded.temperature_c,
                        apparent_temperature_c = excluded.apparent_temperature_c,
                        humidity = excluded.humidity,
                        wind_speed_kph = excluded.wind_speed_kph,
                        precipitation_mm = excluded.precipitation_mm,
                        weather_condition = excluded.weather_condition,
                        weather_code = excluded.weather_code,
                        observation_time = excluded.observation_time,
                        cached_at = excluded.cached_at;
                ";

                await using var command = connection.CreateCommand();
                command.CommandText = upsertSql;
                command.Parameters.AddWithValue("@locationKey", locationKey);
                command.Parameters.AddWithValue("@locationName", weather.Location.Trim());
                command.Parameters.AddWithValue("@tempC", weather.TemperatureCelsius);
                command.Parameters.AddWithValue("@appTempC", weather.ApparentTemperatureCelsius);
                command.Parameters.AddWithValue("@humidity", weather.Humidity);
                command.Parameters.AddWithValue("@windKph", weather.WindSpeedKph);
                command.Parameters.AddWithValue("@precipMm", weather.PrecipitationMm);
                command.Parameters.AddWithValue("@condition", weather.WeatherCondition);
                command.Parameters.AddWithValue("@weatherCode", weather.WeatherCode);
                command.Parameters.AddWithValue("@obsTime", weather.ObservationTime.ToString("o"));
                command.Parameters.AddWithValue("@cachedAt", DateTime.UtcNow.ToString("o"));

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save cached weather for '{weather.Location}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieves a cached weather reading for a location if available and within the maximum allowed age.
        /// </summary>
        public async Task<CurrentWeather?> GetCachedWeatherAsync(
            string locationName,
            TimeSpan? maxAge = null)
        {
            if (string.IsNullOrWhiteSpace(locationName))
            {
                return null;
            }

            try
            {
                var locationKey = locationName.Trim().ToLowerInvariant();

                await using var connection = new SqliteConnection(
                    _connectionString);

                await connection.OpenAsync();

                const string selectSql = @"
                    SELECT location_name, temperature_c, apparent_temperature_c,
                           humidity, wind_speed_kph, precipitation_mm,
                           weather_condition, weather_code, observation_time,
                           cached_at
                    FROM CachedWeather
                    WHERE location_key = @locationKey
                       OR lower(location_name) = @locationKey
                       OR lower(location_name) LIKE @locationPrefix
                    ORDER BY cached_at DESC
                    LIMIT 1;";

                await using var command = connection.CreateCommand();
                command.CommandText = selectSql;
                command.Parameters.AddWithValue("@locationKey", locationKey);
                command.Parameters.AddWithValue(
                    "@locationPrefix",
                    $"{locationKey},%");

                await using var reader = await command.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    return null;
                }

                var cachedAt = DateTime.Parse(
                    reader.GetString(9),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind);

                if (maxAge.HasValue &&
                    DateTime.UtcNow - cachedAt > maxAge.Value)
                {
                    return null;
                }

                return new CurrentWeather
                {
                    Location = reader.GetString(0),
                    TemperatureCelsius = reader.GetDouble(1),
                    ApparentTemperatureCelsius = reader.GetDouble(2),
                    Humidity = reader.GetDouble(3),
                    WindSpeedKph = reader.GetDouble(4),
                    PrecipitationMm = reader.GetDouble(5),
                    WeatherCondition = reader.GetString(6),
                    WeatherCode = reader.GetInt32(7),
                    ObservationTime = DateTime.Parse(
                        reader.GetString(8),
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind),
                    CachedAt = cachedAt
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to retrieve cached weather for '{locationName}': " +
                    ex.Message,
                    ex);
            }
        }
    }
}
