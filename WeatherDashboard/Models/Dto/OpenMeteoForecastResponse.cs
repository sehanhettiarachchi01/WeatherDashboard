using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WeatherDashboard.Models.Dto
{
    /// <summary>
    /// Root DTO representing the JSON response from the Open-Meteo Forecast API.
    /// </summary>
    public class OpenMeteoForecastResponse
    {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("elevation")]
        public double Elevation { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        [JsonPropertyName("timezone_abbreviation")]
        public string? TimezoneAbbreviation { get; set; }

        [JsonPropertyName("utc_offset_seconds")]
        public int UtcOffsetSeconds { get; set; }

        [JsonPropertyName("current")]
        public OpenMeteoCurrentDto? Current { get; set; }

        [JsonPropertyName("daily")]
        public OpenMeteoDailyDto? Daily { get; set; }
    }

    /// <summary>
    /// DTO representing the 'current' weather block from Open-Meteo.
    /// </summary>
    public class OpenMeteoCurrentDto
    {
        [JsonPropertyName("time")]
        public string? Time { get; set; }

        [JsonPropertyName("interval")]
        public int Interval { get; set; }

        [JsonPropertyName("temperature_2m")]
        public double Temperature2m { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public double RelativeHumidity2m { get; set; }

        [JsonPropertyName("apparent_temperature")]
        public double ApparentTemperature { get; set; }

        [JsonPropertyName("precipitation")]
        public double Precipitation { get; set; }

        [JsonPropertyName("weather_code")]
        public int WeatherCode { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double WindSpeed10m { get; set; }
    }

    /// <summary>
    /// DTO representing the 'daily' aggregated forecast block from Open-Meteo.
    /// Note: Open-Meteo returns daily forecasts as parallel arrays.
    /// </summary>
    public class OpenMeteoDailyDto
    {
        [JsonPropertyName("time")]
        public List<string>? Time { get; set; }

        [JsonPropertyName("weather_code")]
        public List<int>? WeatherCode { get; set; }

        [JsonPropertyName("temperature_2m_max")]
        public List<double>? Temperature2mMax { get; set; }

        [JsonPropertyName("temperature_2m_min")]
        public List<double>? Temperature2mMin { get; set; }

        [JsonPropertyName("precipitation_sum")]
        public List<double>? PrecipitationSum { get; set; }
    }
}
