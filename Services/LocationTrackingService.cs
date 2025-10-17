using LocationTracker.Models;

namespace LocationTracker.Services
{
    /// <summary>
    /// Service that manages GPS location tracking and persists location data.
    /// Implements continuous location monitoring with configurable update intervals.
    /// Automatically saves location updates to the database.
    /// </summary>
    public class LocationTrackingService : ILocationTrackingService
    {
        private readonly IDatabaseService _databaseService;
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _isTracking;

        /// <summary>
        /// Time interval between location updates in seconds.
        /// Default is 5 seconds for reasonable accuracy without excessive battery drain.
        /// </summary>
        private const int UpdateIntervalSeconds = 5;

        /// <summary>
        /// Gets a value indicating whether location tracking is currently active.
        /// </summary>
        public bool IsTracking => _isTracking;

        /// <summary>
        /// Event raised when a new location is recorded and saved to the database.
        /// </summary>
        public event EventHandler<LocationData>? LocationUpdated;

        /// <summary>
        /// Initializes a new instance of the LocationTrackingService class.
        /// </summary>
        /// <param name="databaseService">The database service for persisting location data</param>
        public LocationTrackingService(IDatabaseService databaseService)
        {
            _databaseService = databaseService ?? throw new ArgumentNullException(nameof(databaseService));
        }

        /// <summary>
        /// Starts continuous location tracking.
        /// Checks and requests location permissions before starting.
        /// Runs on a background thread to avoid blocking the UI.
        /// </summary>
        /// <returns>A task representing the asynchronous operation</returns>
        public async Task StartTrackingAsync()
        {
            // Prevent multiple tracking instances
            if (_isTracking)
            {
                return;
            }

            // Check if location services are available
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            
            if (status != PermissionStatus.Granted)
            {
                // Request location permission from the user
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (status != PermissionStatus.Granted)
            {
                // User denied permission
                throw new PermissionException("Location permission is required for tracking");
            }

            _isTracking = true;
            _cancellationTokenSource = new CancellationTokenSource();

            // Start tracking on a background thread
            _ = Task.Run(async () => await TrackLocationLoopAsync(_cancellationTokenSource.Token));
        }

        /// <summary>
        /// Stops location tracking and releases resources.
        /// Safe to call even if tracking is not active.
        /// </summary>
        public void StopTracking()
        {
            if (!_isTracking)
            {
                return;
            }

            _isTracking = false;
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }

        /// <summary>
        /// Gets the current device location without starting continuous tracking.
        /// Useful for one-time location queries.
        /// </summary>
        /// <returns>The current location or null if unavailable</returns>
        public async Task<LocationData?> GetCurrentLocationAsync()
        {
            try
            {
                // Request high accuracy location with a reasonable timeout
                var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
                var location = await Geolocation.GetLocationAsync(request);

                if (location == null)
                {
                    return null;
                }

                // Convert to our LocationData model
                return new LocationData
                {
                    Latitude = location.Latitude,
                    Longitude = location.Longitude,
                    Accuracy = location.Accuracy,
                    Timestamp = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                // Log error (in production, use proper logging framework)
                System.Diagnostics.Debug.WriteLine($"Error getting current location: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Continuous loop that periodically retrieves and saves location data.
        /// Runs until cancellation is requested.
        /// </summary>
        /// <param name="cancellationToken">Token to monitor for cancellation requests</param>
        private async Task TrackLocationLoopAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    // Get current location with best accuracy
                    var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10));
                    var location = await Geolocation.GetLocationAsync(request, cancellationToken);

                    if (location != null)
                    {
                        // Create location data model
                        var locationData = new LocationData
                        {
                            Latitude = location.Latitude,
                            Longitude = location.Longitude,
                            Accuracy = location.Accuracy,
                            Timestamp = DateTime.UtcNow
                        };

                        // Save to database
                        await _databaseService.SaveLocationAsync(locationData);

                        // Notify subscribers on the main thread
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            LocationUpdated?.Invoke(this, locationData);
                        });
                    }

                    // Wait for the specified interval before next update
                    await Task.Delay(TimeSpan.FromSeconds(UpdateIntervalSeconds), cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    // Tracking was stopped, exit gracefully
                    break;
                }
                catch (Exception ex)
                {
                    // Log error and continue tracking
                    System.Diagnostics.Debug.WriteLine($"Error in tracking loop: {ex.Message}");
                    
                    // Wait before retrying to avoid rapid failures
                    await Task.Delay(TimeSpan.FromSeconds(UpdateIntervalSeconds), cancellationToken);
                }
            }

            _isTracking = false;
        }
    }
}
