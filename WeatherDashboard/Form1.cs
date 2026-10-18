using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WeatherDashboard.Models;
using WeatherDashboard.Models.Dto;
using WeatherDashboard.Services;

namespace WeatherDashboard
{
    /// <summary>
    /// Main user interface form for the Weather Dashboard application.
    /// Orchestrates Open-Meteo weather querying, SQLite persistence,
    /// dynamic unit conversions, and interactive search history management.
    /// Features automatic cached fallback when live APIs encounter HTTP 503 overload.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly IDatabaseService _databaseService;
        private readonly IWeatherService _weatherService;

        private WeatherReport? _currentReport;
        private bool _isFahrenheit = false;
        private CancellationTokenSource? _activeCts;
        private int _lastHoveredHistoryIndex = -1;

        // Tracks the most recent target to enable one-click user retry
        private (double Latitude, double Longitude)? _lastAttemptedCoords;
        private string _lastAttemptedLocationName = string.Empty;

        /// <summary>
        /// Default parameterless constructor required by Visual Studio Windows Forms Designer.
        /// </summary>
        public Form1() : this(new DatabaseService(), new WeatherService())
        {
        }

        /// <summary>
        /// Dependency-injection constructor enabling custom or mock services.
        /// </summary>
        public Form1(IDatabaseService databaseService, IWeatherService weatherService)
        {
            _databaseService = databaseService ?? throw new ArgumentNullException(nameof(databaseService));
            _weatherService = weatherService ?? throw new ArgumentNullException(nameof(weatherService));

            InitializeComponent();
            SetEmptyState();
        }

        #region Form Lifecycle Events

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                SetStatus("Initializing database...");
                await _databaseService.InitializeDatabaseAsync();
                SetDbStatus("Database: Ready");
                await LoadRecentHistoryAsync();
                SetStatus("Ready");
            }
            catch (Exception ex)
            {
                SetDbStatus("Database: Error");
                ShowFeedback($"Database initialization failed: {ex.Message}", isError: true);
                SetStatus("Database error occurred.");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            CancelActiveRequest();
            if (_weatherService is IDisposable disposableWeather)
            {
                disposableWeather.Dispose();
            }
        }

        #endregion

        #region UI State Management

        /// <summary>
        /// Displays the initial neutral/empty state before any search is executed.
        /// </summary>
        public void SetEmptyState()
        {
            lblCurrentHeader.Text = "CURRENT CONDITIONS";
            lblCurrentHeader.ForeColor = Color.FromArgb(148, 163, 184);

            lblLocation.Text = "Enter a city to display weather";
            lblObservationTime.Text = "Last updated: --";
            lblObservationTime.ForeColor = Color.FromArgb(148, 163, 184);

            lblWeatherSymbol.Text = "🌡️";
            lblTemperature.Text = "--°";
            lblCondition.Text = "No data yet";
            lblFeelsLike.Text = "--°";
            lblHumidity.Text = "--%";
            lblWindSpeed.Text = "-- km/h";
            lblPrecipitation.Text = "-- mm";

            lblForecastHeader.Text = "7-DAY EXTENDED FORECAST";
            lblForecastHeader.ForeColor = Color.FromArgb(248, 250, 252);
            ResetForecastPlaceholders();

            SetStatus("Ready");
            SetUnitStatus(_isFahrenheit ? "Unit: Fahrenheit (°F)" : "Unit: Celsius (°C)");
            DismissFeedback();
        }

        /// <summary>
        /// Toggles loading indicator and controls interaction during asynchronous tasks.
        /// </summary>
        public void SetLoadingState(bool isLoading)
        {
            progressBarLoading.Visible = isLoading;
            btnSearch.Enabled = !isLoading;
            txtCitySearch.Enabled = !isLoading;
            btnLoadHistory.Enabled = !isLoading && lstSearchHistory.SelectedIndex >= 0;
            btnClearHistory.Enabled = !isLoading && lstSearchHistory.Items.Count > 0;
            panelUnit.Enabled = !isLoading;

            if (isLoading)
            {
                DismissFeedback();
            }
        }

        /// <summary>
        /// Displays a notification or error message banner at the top of the form,
        /// with optional amber warning styling and a one-click retry button.
        /// </summary>
        public void ShowFeedback(string message, bool isError = true, bool isWarning = false, bool canRetry = false)
        {
            if (isWarning)
            {
                panelFeedback.BackColor = Color.FromArgb(146, 64, 14); // Amber 800
                lblFeedback.ForeColor = Color.FromArgb(254, 243, 199); // Amber 100
            }
            else if (isError)
            {
                panelFeedback.BackColor = Color.FromArgb(153, 27, 27); // Red 800
                lblFeedback.ForeColor = Color.FromArgb(254, 226, 226); // Red 100
            }
            else
            {
                panelFeedback.BackColor = Color.FromArgb(6, 95, 70); // Emerald 800
                lblFeedback.ForeColor = Color.FromArgb(209, 250, 229); // Emerald 100
            }

            lblFeedback.Text = message;
            btnRetryFeedback.Visible = canRetry;
            panelFeedback.Visible = true;
        }

        /// <summary>
        /// Hides the feedback banner and resets retry visibility.
        /// </summary>
        public void DismissFeedback()
        {
            panelFeedback.Visible = false;
            btnRetryFeedback.Visible = false;
        }

        public void SetStatus(string message)
        {
            statusLabel.Text = message;
        }

        public void SetUnitStatus(string unitMessage)
        {
            statusUnitLabel.Text = unitMessage;
        }

        public void SetDbStatus(string dbMessage)
        {
            statusDbLabel.Text = dbMessage;
        }

        private void ResetForecastPlaceholders()
        {
            Label[] dayTitles = [lblDayTitle1, lblDayTitle2, lblDayTitle3, lblDayTitle4, lblDayTitle5, lblDayTitle6, lblDayTitle7];
            Label[] dayDates = [lblDayDate1, lblDayDate2, lblDayDate3, lblDayDate4, lblDayDate5, lblDayDate6, lblDayDate7];
            Label[] daySymbols = [lblDaySymbol1, lblDaySymbol2, lblDaySymbol3, lblDaySymbol4, lblDaySymbol5, lblDaySymbol6, lblDaySymbol7];
            Label[] dayConditions = [lblDayCondition1, lblDayCondition2, lblDayCondition3, lblDayCondition4, lblDayCondition5, lblDayCondition6, lblDayCondition7];
            Label[] dayMaxTemps = [lblDayMaxTemp1, lblDayMaxTemp2, lblDayMaxTemp3, lblDayMaxTemp4, lblDayMaxTemp5, lblDayMaxTemp6, lblDayMaxTemp7];
            Label[] dayMinTemps = [lblDayMinTemp1, lblDayMinTemp2, lblDayMinTemp3, lblDayMinTemp4, lblDayMinTemp5, lblDayMinTemp6, lblDayMinTemp7];
            Label[] dayRains = [lblDayRain1, lblDayRain2, lblDayRain3, lblDayRain4, lblDayRain5, lblDayRain6, lblDayRain7];

            for (var i = 0; i < 7; i++)
            {
                dayTitles[i].Text = $"Day {i + 1}";
                dayDates[i].Text = "--/--";
                daySymbols[i].Text = "☀️";
                dayConditions[i].Text = "--";
                dayMaxTemps[i].Text = "--°";
                dayMinTemps[i].Text = "Min: --°";
                dayRains[i].Text = "Rain: --";
            }
        }

        #endregion

        #region Weather & History Orchestration

        private async Task LoadRecentHistoryAsync()
        {
            try
            {
                var history = await _databaseService.GetRecentSearchesAsync(15);

                lstSearchHistory.BeginUpdate();
                lstSearchHistory.Items.Clear();
                foreach (var item in history)
                {
                    lstSearchHistory.Items.Add(item);
                }
                lstSearchHistory.EndUpdate();

                btnLoadHistory.Enabled = lstSearchHistory.SelectedIndex >= 0;
                btnClearHistory.Enabled = lstSearchHistory.Items.Count > 0;
            }
            catch (Exception ex)
            {
                ShowFeedback($"Failed to load search history: {ex.Message}", isError: true);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            var query = txtCitySearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                ShowFeedback("Please enter a city or location name to search.", isError: true);
                txtCitySearch.Focus();
                return;
            }

            DismissFeedback();
            CancelActiveRequest();
            _activeCts = new CancellationTokenSource();
            var token = _activeCts.Token;

            try
            {
                SetLoadingState(true);
                SetStatus($"Searching locations for '{query}'...");

                List<GeocodingLocationDto> locations;
                try
                {
                    locations = await _weatherService.SearchLocationsAsync(query, 5, token);
                }
                catch (Exception geocodeEx) when (geocodeEx is HttpRequestException or InvalidOperationException)
                {
                    // If geocoding fails due to 503 overload, check if we have cached weather for this city name
                    SetStatus("Geocoding service unavailable. Checking offline cache...");
                    var cachedFallback = await _databaseService.GetCachedWeatherAsync(query, TimeSpan.FromHours(24));
                    if (cachedFallback != null)
                    {
                        _currentReport = new WeatherReport
                        {
                            Current = cachedFallback,
                            Forecast = new List<DailyForecast>()
                        };

                        DisplayCachedWeatherReport(cachedFallback);

                        var is503 = geocodeEx.Message.Contains("503") || geocodeEx.Message.Contains("overloaded", StringComparison.OrdinalIgnoreCase);
                        var reason = is503 ? "Open-Meteo service is overloaded (HTTP 503)" : "Location lookup service unreachable";
                        ShowFeedback($"{reason}. Displaying cached reading for '{cachedFallback.Location}'.", isError: false, isWarning: true, canRetry: true);
                        SetStatus($"[Cached Fallback] Displaying offline data for '{cachedFallback.Location}'.");
                        SetDbStatus("Database: Cached Fallback");
                        return;
                    }

                    // No cached entry available
                    _currentReport = null;
                    SetEmptyState();
                    var is503Outage = geocodeEx.Message.Contains("503") || geocodeEx.Message.Contains("overloaded", StringComparison.OrdinalIgnoreCase);
                    var errMsg = is503Outage
                        ? $"Open-Meteo service is currently overloaded (HTTP 503) and no cached data is available for '{query}'. Please retry shortly."
                        : $"Geocoding service error: {geocodeEx.Message}";
                    ShowFeedback(errMsg, isError: true, isWarning: false, canRetry: true);
                    SetStatus("Service overloaded (503) - no cache available.");
                    return;
                }

                if (locations.Count == 0)
                {
                    ShowFeedback($"No locations found matching '{query}'. Please check the spelling.", isError: true);
                    SetStatus("No matching location found.");
                    return;
                }

                GeocodingLocationDto selectedLocation;

                if (locations.Count == 1)
                {
                    selectedLocation = locations[0];
                }
                else
                {
                    // Multiple matches: allow user to choose the intended city/country
                    using var dialog = new LocationSelectionDialog(query, locations);
                    if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedLocation == null)
                    {
                        SetStatus("Location selection cancelled.");
                        return;
                    }
                    selectedLocation = dialog.SelectedLocation;
                }

                await ExecuteWeatherLookupAsync(selectedLocation.Latitude, selectedLocation.Longitude, selectedLocation.DisplayName);
            }
            catch (OperationCanceledException)
            {
                SetStatus("Search cancelled.");
            }
            catch (Exception ex)
            {
                ShowFeedback($"Search Error: {ex.Message}", isError: true, isWarning: false, canRetry: true);
                SetStatus("Error during search.");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        /// <summary>
        /// Central method to fetch weather with automated retry, cache fallback on 503/network outage,
        /// and clear labelling of cached versus live data.
        /// </summary>
        private async Task ExecuteWeatherLookupAsync(double? latitude, double? longitude, string locationName)
        {
            _lastAttemptedCoords = (latitude.HasValue && longitude.HasValue) ? (latitude.Value, longitude.Value) : null;
            _lastAttemptedLocationName = locationName;

            DismissFeedback();
            CancelActiveRequest();
            _activeCts = new CancellationTokenSource();
            var token = _activeCts.Token;

            try
            {
                SetLoadingState(true);
                SetStatus($"Fetching live weather for '{locationName}'...");

                WeatherReport report;
                if (latitude.HasValue && longitude.HasValue)
                {
                    report = await _weatherService.GetWeatherByCoordinatesAsync(latitude.Value, longitude.Value, locationName, token);
                }
                else
                {
                    report = await _weatherService.GetWeatherByCityAsync(locationName, token);
                }

                _currentReport = report;

                // Cache fresh current weather reading in SQLite
                try
                {
                    await _databaseService.SaveCachedWeatherAsync(report.Current);
                    SetDbStatus("Database: Ready");
                }
                catch (Exception cacheException)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Weather cache save failed: {cacheException}");

                    SetDbStatus("Database: Cache unavailable");
                }

                try
                {
                    await _databaseService.SaveSearchAsync(
                        locationName,
                        latitude,
                        longitude);

                    await LoadRecentHistoryAsync();
                }
                catch (Exception historyException)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Search history update failed: {historyException}");

                    SetDbStatus("Database: History unavailable");
                }

                DisplayWeatherReport(report);
                SetStatus($"Weather updated for '{locationName}' ({DateTime.Now:HH:mm:ss}).");
                SetDbStatus("Database: Ready");
            }
            catch (OperationCanceledException)
            {
                SetStatus("Request cancelled.");
            }
            catch (Exception ex)
            {
                // Live request failed after all bounded retries -> attempt cached fallback
                SetStatus($"Live weather request failed for '{locationName}'. Checking cache...");

                CurrentWeather? cached = null;
                try
                {
                    cached = await _databaseService.GetCachedWeatherAsync(locationName, TimeSpan.FromHours(24));
                }
                catch { }

                if (cached != null)
                {
                    // Fallback to cached reading
                    _currentReport = new WeatherReport
                    {
                        Current = cached,
                        Forecast = new List<DailyForecast>() // Do not fabricate forecast
                    };

                    DisplayCachedWeatherReport(cached);

                    var is503 = ex.Message.Contains("503") || ex.Message.Contains("overloaded", StringComparison.OrdinalIgnoreCase);
                    var reason = is503 ? "Open-Meteo service is temporarily overloaded (HTTP 503)" : "Live weather service unreachable";

                    var cacheTimeStr = cached.CachedAt.HasValue
                        ? cached.CachedAt.Value.ToLocalTime().ToString("g")
                        : cached.ObservationTime.ToLocalTime().ToString("g");

                    ShowFeedback($"{reason}. Displaying cached reading from {cacheTimeStr}.", isError: false, isWarning: true, canRetry: true);
                    SetStatus($"[Cached Fallback] Displaying offline reading for '{locationName}'.");
                    SetDbStatus("Database: Cached Fallback");
                }
                else
                {
                    // No cache available or expired
                    _currentReport = null;
                    SetEmptyState();

                    var is503 = ex.Message.Contains("503") || ex.Message.Contains("overloaded", StringComparison.OrdinalIgnoreCase);
                    var errorMsg = is503
                        ? $"Open-Meteo service is currently overloaded (HTTP 503) and no cached data is available for '{locationName}'. Please retry shortly."
                        : $"Failed to retrieve live weather for '{locationName}' ({ex.Message}) and no cached reading was found.";

                    ShowFeedback(errorMsg, isError: true, isWarning: false, canRetry: true);
                    SetStatus("Service overloaded (503) - no cache available.");
                    SetDbStatus("Database: Ready");
                }
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void DisplayWeatherReport(WeatherReport report)
        {
            lblCurrentHeader.Text = "CURRENT CONDITIONS";
            lblCurrentHeader.ForeColor = Color.FromArgb(148, 163, 184);

            lblLocation.Text = report.Current.Location;
            lblObservationTime.Text = $"Observed: {report.Current.ObservationTime.ToLocalTime():yyyy-MM-dd HH:mm}";
            lblObservationTime.ForeColor = Color.FromArgb(148, 163, 184);

            lblWeatherSymbol.Text = WeatherConditionHelper.GetWeatherSymbol(report.Current.WeatherCode);
            lblCondition.Text = report.Current.WeatherCondition;
            lblHumidity.Text = $"{report.Current.Humidity:F0}%";
            lblWindSpeed.Text = $"{report.Current.WindSpeedKph:F1} km/h";
            lblPrecipitation.Text = $"{report.Current.PrecipitationMm:F1} mm";

            UpdateTemperatureDisplays();

            lblForecastHeader.Text = "7-DAY EXTENDED FORECAST";
            lblForecastHeader.ForeColor = Color.FromArgb(248, 250, 252);
            DisplayForecast(report.Forecast);
        }

        /// <summary>
        /// Displays cached weather data with clear offline labelling,
        /// timestamp of when the reading was cached, and blanks out forecast.
        /// </summary>
        private void DisplayCachedWeatherReport(CurrentWeather cached)
        {
            lblCurrentHeader.Text = "CURRENT CONDITIONS (CACHED OFFLINE)";
            lblCurrentHeader.ForeColor = Color.FromArgb(251, 191, 36); // Amber warning

            lblLocation.Text = cached.Location;
            var cachedTime = cached.CachedAt?.ToLocalTime() ?? cached.ObservationTime.ToLocalTime();
            lblObservationTime.Text = $"Cached at: {cachedTime:yyyy-MM-dd HH:mm} (Observation: {cached.ObservationTime.ToLocalTime():HH:mm})";
            lblObservationTime.ForeColor = Color.FromArgb(251, 191, 36);

            lblWeatherSymbol.Text = WeatherConditionHelper.GetWeatherSymbol(cached.WeatherCode);
            lblCondition.Text = $"{cached.WeatherCondition} (Cached)";
            lblHumidity.Text = $"{cached.Humidity:F0}%";
            lblWindSpeed.Text = $"{cached.WindSpeedKph:F1} km/h";
            lblPrecipitation.Text = $"{cached.PrecipitationMm:F1} mm";

            UpdateTemperatureDisplays();

            // Clear forecast and display offline notice in header
            lblForecastHeader.Text = "7-DAY EXTENDED FORECAST (UNAVAILABLE IN CACHED MODE)";
            lblForecastHeader.ForeColor = Color.FromArgb(148, 163, 184);
            ResetForecastPlaceholders();
        }

        private void UpdateTemperatureDisplays()
        {
            if (_currentReport == null) return;

            if (_isFahrenheit)
            {
                lblTemperature.Text = $"{_currentReport.Current.TemperatureFahrenheit:F1}°";
                lblFeelsLike.Text = $"{_currentReport.Current.ApparentTemperatureFahrenheit:F1}°F";
            }
            else
            {
                lblTemperature.Text = $"{_currentReport.Current.TemperatureCelsius:F1}°";
                lblFeelsLike.Text = $"{_currentReport.Current.ApparentTemperatureCelsius:F1}°C";
            }

            if (_currentReport.Forecast.Count > 0)
            {
                DisplayForecast(_currentReport.Forecast);
            }
        }

        private void DisplayForecast(List<DailyForecast> forecast)
        {
            Label[] dayTitles = [lblDayTitle1, lblDayTitle2, lblDayTitle3, lblDayTitle4, lblDayTitle5, lblDayTitle6, lblDayTitle7];
            Label[] dayDates = [lblDayDate1, lblDayDate2, lblDayDate3, lblDayDate4, lblDayDate5, lblDayDate6, lblDayDate7];
            Label[] daySymbols = [lblDaySymbol1, lblDaySymbol2, lblDaySymbol3, lblDaySymbol4, lblDaySymbol5, lblDaySymbol6, lblDaySymbol7];
            Label[] dayConditions = [lblDayCondition1, lblDayCondition2, lblDayCondition3, lblDayCondition4, lblDayCondition5, lblDayCondition6, lblDayCondition7];
            Label[] dayMaxTemps = [lblDayMaxTemp1, lblDayMaxTemp2, lblDayMaxTemp3, lblDayMaxTemp4, lblDayMaxTemp5, lblDayMaxTemp6, lblDayMaxTemp7];
            Label[] dayMinTemps = [lblDayMinTemp1, lblDayMinTemp2, lblDayMinTemp3, lblDayMinTemp4, lblDayMinTemp5, lblDayMinTemp6, lblDayMinTemp7];
            Label[] dayRains = [lblDayRain1, lblDayRain2, lblDayRain3, lblDayRain4, lblDayRain5, lblDayRain6, lblDayRain7];

            for (var i = 0; i < 7; i++)
            {
                if (i < forecast.Count)
                {
                    var day = forecast[i];
                    dayTitles[i].Text = day.Date.ToString("ddd").ToUpperInvariant();
                    dayDates[i].Text = day.Date.ToString("MMM d");
                    daySymbols[i].Text = WeatherConditionHelper.GetWeatherSymbol(day.WeatherCode);
                    dayConditions[i].Text = day.WeatherCondition;
                    dayMaxTemps[i].Text = _isFahrenheit ? $"{day.MaxTemperatureFahrenheit:F0}°" : $"{day.MaxTemperatureCelsius:F0}°";
                    dayMinTemps[i].Text = _isFahrenheit ? $"Min: {day.MinTemperatureFahrenheit:F0}°" : $"Min: {day.MinTemperatureCelsius:F0}°";
                    dayRains[i].Text = $"Rain: {day.PrecipitationMm:F1} mm";
                }
                else
                {
                    dayTitles[i].Text = $"Day {i + 1}";
                    dayDates[i].Text = "--/--";
                    daySymbols[i].Text = "☀️";
                    dayConditions[i].Text = "--";
                    dayMaxTemps[i].Text = "--°";
                    dayMinTemps[i].Text = "Min: --°";
                    dayRains[i].Text = "Rain: --";
                }
            }
        }

        private void CancelActiveRequest()
        {
            if (_activeCts != null)
            {
                try
                {
                    _activeCts.Cancel();
                    _activeCts.Dispose();
                }
                catch { }
                _activeCts = null;
            }
        }

        #endregion

        #region User Event Handlers

        private void txtCitySearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch.PerformClick();
            }
        }

        private void rbCelsius_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbCelsius.Checked) return;

            _isFahrenheit = false;
            rbCelsius.ForeColor = Color.FromArgb(56, 189, 248);
            rbFahrenheit.ForeColor = Color.FromArgb(248, 250, 252);
            SetUnitStatus("Unit: Celsius (°C)");
            UpdateTemperatureDisplays();
        }

        private void rbFahrenheit_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbFahrenheit.Checked) return;

            _isFahrenheit = true;
            rbFahrenheit.ForeColor = Color.FromArgb(56, 189, 248);
            rbCelsius.ForeColor = Color.FromArgb(248, 250, 252);
            SetUnitStatus("Unit: Fahrenheit (°F)");
            UpdateTemperatureDisplays();
        }

        private void btnDismissFeedback_Click(object sender, EventArgs e)
        {
            DismissFeedback();
        }

        private async void btnRetryFeedback_Click(object sender, EventArgs e)
        {
            DismissFeedback();

            if (_lastAttemptedCoords.HasValue && !string.IsNullOrWhiteSpace(_lastAttemptedLocationName))
            {
                await ExecuteWeatherLookupAsync(_lastAttemptedCoords.Value.Latitude, _lastAttemptedCoords.Value.Longitude, _lastAttemptedLocationName);
            }
            else if (!string.IsNullOrWhiteSpace(_lastAttemptedLocationName))
            {
                await ExecuteWeatherLookupAsync(null, null, _lastAttemptedLocationName);
            }
            else if (!string.IsNullOrWhiteSpace(txtCitySearch.Text))
            {
                btnSearch.PerformClick();
            }
        }

        private void lstSearchHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnLoadHistory.Enabled = lstSearchHistory.SelectedIndex >= 0;
        }

        private void lstSearchHistory_DoubleClick(object sender, EventArgs e)
        {
            if (lstSearchHistory.SelectedIndex >= 0)
            {
                btnLoadHistory.PerformClick();
            }
        }

        private void lstSearchHistory_MouseMove(object sender, MouseEventArgs e)
        {
            var index = lstSearchHistory.IndexFromPoint(e.Location);
            if (index >= 0 && index < lstSearchHistory.Items.Count)
            {
                if (index != _lastHoveredHistoryIndex)
                {
                    _lastHoveredHistoryIndex = index;
                    var item = lstSearchHistory.Items[index];
                    toolTipHistory.SetToolTip(lstSearchHistory, item.ToString());
                }
            }
            else
            {
                _lastHoveredHistoryIndex = -1;
                toolTipHistory.SetToolTip(lstSearchHistory, string.Empty);
            }
        }

        private async void btnLoadHistory_Click(object sender, EventArgs e)
        {
            if (lstSearchHistory.SelectedItem is not SearchHistoryItem item)
            {
                ShowFeedback("Please select a location from search history.", isError: true);
                return;
            }

            txtCitySearch.Text = item.LocationName;
            await ExecuteWeatherLookupAsync(item.Latitude, item.Longitude, item.LocationName);
        }

        private async void btnClearHistory_Click(object sender, EventArgs e)
        {
            if (lstSearchHistory.Items.Count == 0) return;

            var confirm = MessageBox.Show(
                "Are you sure you want to clear your entire search history?",
                "Confirm Clear History",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                await _databaseService.ClearSearchHistoryAsync();
                await LoadRecentHistoryAsync();
                ShowFeedback("Search history cleared successfully.", isError: false);
                SetStatus("Search history cleared.");
            }
            catch (Exception ex)
            {
                ShowFeedback($"Failed to clear search history: {ex.Message}", isError: true);
            }
        }

        #endregion
    }
}
