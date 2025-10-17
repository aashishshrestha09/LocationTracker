namespace LocationTracker.Services;

/// <summary>
/// Interface for managing application permissions.
/// </summary>
public interface IPermissionService
{
    /// <summary>
    /// Checks if location permission is granted.
    /// </summary>
    /// <returns>True if permission is granted, false otherwise.</returns>
    Task<bool> CheckLocationPermissionAsync();

    /// <summary>
    /// Requests location permission from the user.
    /// </summary>
    /// <returns>True if permission was granted, false otherwise.</returns>
    Task<bool> RequestLocationPermissionAsync();

    /// <summary>
    /// Checks if location services are enabled on the device.
    /// </summary>
    /// <returns>True if location services are available, false otherwise.</returns>
    Task<bool> IsLocationServiceEnabledAsync();

    /// <summary>
    /// Opens the app settings page for the user to manage permissions.
    /// </summary>
    Task OpenAppSettingsAsync();
}
