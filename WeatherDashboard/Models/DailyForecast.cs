using System;

namespace WeatherDashboard.Models
{
    public class DailyForecast
    {
        public DateTime Date { get; set; }

        public double MinTemperatureCelsius { get; set; }

        public double MaxTemperatureCelsius { get; set; }

        public double PrecipitationMm { get; set; }

        public string WeatherCondition { get; set; } = "Unknown";

        public int WeatherCode { get; set; }

        public double MinTemperatureFahrenheit => Math.Round((MinTemperatureCelsius * 9.0 / 5.0) + 32, 1);

        public double MaxTemperatureFahrenheit => Math.Round((MaxTemperatureCelsius * 9.0 / 5.0) + 32, 1);
    }
}
