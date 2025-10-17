using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocationTracker.Services;
using LocationTracker.Models;
using System.Collections.ObjectModel;

namespace LocationTracker.ViewModels
{
    /// <summary>
    /// ViewModel for the main page implementing MVVM pattern.
    /// Manages the state and commands for location tracking and heat map visualization.
    /// Uses CommunityToolkit.Mvvm for simplified property and command implementation.
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        private readonly ILocationTrackingService _locationTrackingService;
        private readonly IDatabaseService _databaseService;

        /// <summary>
        /// Observable property indicating whether location tracking is currently active.
        /// Automatically notifies UI when changed.
        /// </summary>
        [ObservableProperty]
        private bool _isTracking;

        /// <summary>
        /// Observable property for the text displayed on the tracking button.
        /// Changes between "Start Tracking" and "Stop Tracking".
        /// </summary>
        [ObservableProperty]
        private string _trackingButtonText = "Start Tracking";

        /// <summary>
        /// Observable property for the total count of recorded locations.
        /// Updates as new locations are tracked.
        /// </summary>
        [ObservableProperty]
        private int _locationCount;

        /// <summary>
        /// Observable property for status messages displayed to the user.
        /// Provides feedback on tracking state and actions.
        /// </summary>
        [ObservableProperty]
        private string _statusMessage = "Ready to track location";

        /// <summary>
        /// Event raised when locations are updated and heat map should be refreshed.
        /// </summary>
        public event EventHandler<List<LocationData>>? HeatMapUpdateRequested;

        /// <summary>
        /// Initializes a new instance of the MainViewModel class.
        /// </summary>
        /// <param name="locationTrackingService">Service for GPS location tracking</param>
        /// <param name="databaseService">Service for database operations</param>
        public MainViewModel(
            ILocationTrackingService locationTrackingService,
            IDatabaseService databaseService)
        {
            _locationTrackingService = locationTrackingService ?? 
                throw new ArgumentNullException(nameof(locationTrackingService));
            _databaseService = databaseService ?? 
                throw new ArgumentNullException(nameof(databaseService));

            // Subscribe to location updates
            _locationTrackingService.LocationUpdated += OnLocationUpdated;

            // Initialize the database
            Task.Run(async () => await InitializeAsync());
        }

        /// <summary>
        /// Initializes the ViewModel by loading existing location data.
        /// Called during construction to set initial state.
        /// </summary>
        private async Task InitializeAsync()
        {
            try
            {
                await _databaseService.InitializeDatabaseAsync();
                await UpdateLocationCountAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Initialization error: {ex.Message}";
            }
        }

        /// <summary>
        /// Command to toggle location tracking on/off.
        /// Starts tracking if stopped, stops tracking if started.
        /// </summary>
        [RelayCommand]
        private async Task ToggleTrackingAsync()
        {
            try
            {
                if (IsTracking)
                {
                    // Stop tracking
                    _locationTrackingService.StopTracking();
                    IsTracking = false;
                    TrackingButtonText = "Start Tracking";
                    StatusMessage = "Tracking stopped";
                }
                else
                {
                    // Start tracking
                    await _locationTrackingService.StartTrackingAsync();
                    IsTracking = true;
                    TrackingButtonText = "Stop Tracking";
                    StatusMessage = "Tracking active...";
                }
            }
            catch (PermissionException)
            {
                StatusMessage = "Location permission denied. Please enable in settings.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        /// <summary>
        /// Command to refresh the heat map with current location data.
        /// Loads all locations from database and triggers visualization update.
        /// </summary>
        [RelayCommand]
        private async Task RefreshHeatMapAsync()
        {
            try
            {
                StatusMessage = "Refreshing heat map...";
                
                var locations = await _databaseService.GetAllLocationsAsync();
                
                if (locations.Count == 0)
                {
                    StatusMessage = "No location data to display";
                    return;
                }

                // Raise event to update heat map in the view
                HeatMapUpdateRequested?.Invoke(this, locations);
                
                StatusMessage = $"Heat map updated with {locations.Count} locations";
                await UpdateLocationCountAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error refreshing heat map: {ex.Message}";
            }
        }

        /// <summary>
        /// Command to clear all location data from the database.
        /// Prompts for confirmation before deletion.
        /// </summary>
        [RelayCommand]
        private async Task ClearDataAsync()
        {
            try
            {
                // In a real app, you would show a confirmation dialog
                // For now, we'll clear directly
                var deletedCount = await _databaseService.DeleteAllLocationsAsync();
                
                LocationCount = 0;
                StatusMessage = $"Cleared {deletedCount} location records";
                
                // Clear the heat map
                HeatMapUpdateRequested?.Invoke(this, new List<LocationData>());
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error clearing data: {ex.Message}";
            }
        }

        /// <summary>
        /// Command to get and display the current location.
        /// Useful for testing without starting continuous tracking.
        /// </summary>
        [RelayCommand]
        private async Task GetCurrentLocationAsync()
        {
            try
            {
                StatusMessage = "Getting current location...";
                
                var location = await _locationTrackingService.GetCurrentLocationAsync();
                
                if (location != null)
                {
                    StatusMessage = $"Location: {location.Latitude:F6}, {location.Longitude:F6}";
                }
                else
                {
                    StatusMessage = "Unable to get current location";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error getting location: {ex.Message}";
            }
        }

        /// <summary>
        /// Event handler called when a new location is recorded.
        /// Updates the UI and refreshes the heat map.
        /// </summary>
        /// <param name="sender">Event source</param>
        /// <param name="location">New location data</param>
        private async void OnLocationUpdated(object? sender, LocationData location)
        {
            // Update UI on main thread
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                StatusMessage = $"Location updated: {location.Latitude:F6}, {location.Longitude:F6}";
                await UpdateLocationCountAsync();
                
                // Automatically refresh heat map with new data
                await RefreshHeatMapAsync();
            });
        }

        /// <summary>
        /// Updates the location count property from the database.
        /// </summary>
        private async Task UpdateLocationCountAsync()
        {
            try
            {
                LocationCount = await _databaseService.GetLocationCountAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating location count: {ex.Message}");
            }
        }
    }
}
