using LocationTracker.Models;

namespace LocationTracker.Services
{
    /// <summary>
    /// Interface defining the contract for location tracking operations.
    /// Provides methods to start, stop, and monitor GPS location tracking.
    /// </summary>
    public interface ILocationTrackingService
    {
        /// <summary>
        /// Gets a value indicating whether location tracking is currently active.
        /// </summary>
        bool IsTracking { get; }

        /// <summary>
        /// Event raised when a new location is recorded.
        /// Subscribers can use this to update UI or perform other actions.
        /// </summary>
        event EventHandler<LocationData>? LocationUpdated;

        /// <summary>
        /// Starts continuous location tracking.
        /// Requests location permissions if not already granted.
        /// </summary>
        /// <returns>A task representing the asynchronous start operation</returns>
        Task StartTrackingAsync();

        /// <summary>
        /// Stops location tracking and cleans up resources.
        /// </summary>
        void StopTracking();

        /// <summary>
        /// Gets the current location without starting continuous tracking.
        /// </summary>
        /// <returns>The current location or null if unavailable</returns>
        Task<LocationData?> GetCurrentLocationAsync();
    }
}
