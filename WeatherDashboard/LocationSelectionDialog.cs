using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WeatherDashboard.Models.Dto;

namespace WeatherDashboard
{
    /// <summary>
    /// Modal dialog allowing the user to disambiguate and select a specific location
    /// when a search query returns multiple geographic matches.
    /// </summary>
    public partial class LocationSelectionDialog : Form
    {
        private readonly List<GeocodingLocationDto> _locations;

        /// <summary>
        /// Gets the location chosen by the user, or null if cancelled.
        /// </summary>
        public GeocodingLocationDto? SelectedLocation { get; private set; }

        public LocationSelectionDialog(string query, List<GeocodingLocationDto> locations)
        {
            InitializeComponent();
            _locations = locations ?? new List<GeocodingLocationDto>();

            lblSubtitle.Text = $"Multiple locations found for '{query}'. Please choose one:";

            foreach (var loc in _locations)
            {
                lstLocations.Items.Add(loc.DisplayName);
            }

            if (lstLocations.Items.Count > 0)
            {
                lstLocations.SelectedIndex = 0;
            }
        }

        private void lstLocations_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSelect.Enabled = lstLocations.SelectedIndex >= 0;
        }

        private void lstLocations_DoubleClick(object sender, EventArgs e)
        {
            if (lstLocations.SelectedIndex >= 0)
            {
                ConfirmSelection();
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            ConfirmSelection();
        }

        private void ConfirmSelection()
        {
            var index = lstLocations.SelectedIndex;
            if (index >= 0 && index < _locations.Count)
            {
                SelectedLocation = _locations[index];
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SelectedLocation = null;
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
