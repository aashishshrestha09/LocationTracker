using LocationTracker.ViewModels;
using LocationTracker.Controls;
using LocationTracker.Services;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace LocationTracker.Views
{
    /// <summary>
    /// Main page of the application that displays the map and controls.
    /// Integrates the heat map visualization with the .NET MAUI Map control.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _viewModel;
        private HeatMapLayer? _heatMapLayer;

        /// <summary>
        /// Initializes a new instance of the MainPage class.
        /// Sets up the ViewModel and heat map layer.
        /// </summary>
        /// <param name="viewModel">The ViewModel for this page</param>
        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
            BindingContext = _viewModel;

            // Subscribe to heat map update events
            _viewModel.HeatMapUpdateRequested += OnHeatMapUpdateRequested;

            // Initialize the map
            InitializeMap();
        }

        /// <summary>
        /// Initializes the map control and heat map layer.
        /// Called during page construction.
        /// </summary>
        private void InitializeMap()
        {
            // Create heat map layer for the map
            _heatMapLayer = new HeatMapLayer(MapControl);

            // Set initial map location (will be updated when locations are loaded)
            // Default to a reasonable zoom level
            var location = new Microsoft.Maui.Devices.Sensors.Location(37.7749, -122.4194); // San Francisco as default
            MapControl.MoveToRegion(MapSpan.FromCenterAndRadius(location, Distance.FromMiles(1)));
        }

        /// <summary>
        /// Event handler for heat map update requests from the ViewModel.
        /// Updates the heat map visualization with new location data.
        /// </summary>
        /// <param name="sender">Event source (ViewModel)</param>
        /// <param name="locations">Updated list of locations to visualize</param>
        private void OnHeatMapUpdateRequested(object? sender, List<Models.LocationData> locations)
        {
            // Update heat map on the main thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _heatMapLayer?.UpdateHeatMap(locations);
            });
        }

        /// <summary>
        /// Called when the page appears on screen.
        /// Good place to refresh data or start services.
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Automatically load and display existing location data
            _viewModel.RefreshHeatMapCommand.Execute(null);
        }

        /// <summary>
        /// Called when the page disappears from screen.
        /// Clean up resources and stop tracking if needed.
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            // Stop tracking when leaving the page
            if (_viewModel.IsTracking)
            {
                _viewModel.ToggleTrackingCommand.Execute(null);
            }
        }
    }
}
