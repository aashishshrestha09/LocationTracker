using Microsoft.Extensions.Logging;

namespace LocationTracker.Services;

/// <summary>
/// Service for managing permissions with proper error handling and logging.
/// </summary>
public class PermissionService : IPermissionService
{
    private readonly ILogger<PermissionService> _logger;
    private readonly Dictionary<Permissions.BasePermission, PermissionStatus> _permissionCache;
    private readonly SemaphoreSlim _permissionSemaphore;

    /// <summary>
    /// Initializes a new instance of the PermissionService class.
    /// </summary>
    /// <param name="logger">Logger for tracking permission events.</param>
    public PermissionService(ILogger<PermissionService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _permissionCache = new Dictionary<Permissions.BasePermission, PermissionStatus>();
        _permissionSemaphore = new SemaphoreSlim(1, 1);

        _logger.LogInformation("PermissionService initialized");
    }

    /// <inheritdoc />
    public async Task<bool> CheckLocationPermissionAsync()
    {
        try
        {
            _logger.LogDebug("Checking location permission status...");

            await _permissionSemaphore.WaitAsync();
            try
            {
                var permission = new Permissions.LocationWhenInUse();
                
                // Check cache first
                if (_permissionCache.TryGetValue(permission, out var cachedStatus) && 
                    cachedStatus != PermissionStatus.Unknown)
                {
                    var hasPermission = cachedStatus == PermissionStatus.Granted;
                    _logger.LogDebug("Location permission status (cached): {Status}", cachedStatus);
                    return hasPermission;
                }

                // Check actual permission status
                var status = await permission.CheckStatusAsync();
                _permissionCache[permission] = status;

                var result = status == PermissionStatus.Granted;
                _logger.LogInformation("Location permission status: {Status}", status);
                return result;
            }
            finally
            {
                _permissionSemaphore.Release();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking location permission");
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<bool> RequestLocationPermissionAsync()
    {
        try
        {
            _logger.LogInformation("Requesting location permission...");

            await _permissionSemaphore.WaitAsync();
            try
            {
                var permission = new Permissions.LocationWhenInUse();
                var status = await permission.RequestAsync();
                
                // Update cache
                _permissionCache[permission] = status;

                var result = status == PermissionStatus.Granted;
                _logger.LogInformation("Location permission request result: {Status}", status);
                
                if (!result)
                {
                    _logger.LogWarning("Location permission was denied by user");
                }

                return result;
            }
            finally
            {
                _permissionSemaphore.Release();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error requesting location permission");
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<bool> IsLocationServiceEnabledAsync()
    {
        try
        {
            _logger.LogDebug("Checking if location services are enabled...");

            // Check if location services are available on the device
            var isAvailable = await Task.Run(() =>
            {
                try
                {
                    // This will throw if location services are not available
                    return Geolocation.Default != null;
                }
                catch (FeatureNotSupportedException)
                {
                    return false;
                }
                catch (Exception)
                {
                    return false;
                }
            });

            _logger.LogDebug("Location services available: {Available}", isAvailable);
            return isAvailable;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking location service availability");
            return false;
        }
    }

    /// <inheritdoc />
    public async Task OpenAppSettingsAsync()
    {
        try
        {
            _logger.LogInformation("Opening app settings for permission management...");
            await Task.Run(() => AppInfo.ShowSettingsUI());
            _logger.LogDebug("App settings opened successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error opening app settings");
        }
    }

    /// <summary>
    /// Clears the permission cache.
    /// </summary>
    public void ClearPermissionCache()
    {
        try
        {
            _logger.LogDebug("Clearing permission cache...");
            
            lock (_permissionCache)
            {
                _permissionCache.Clear();
            }
            
            _logger.LogDebug("Permission cache cleared");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing permission cache");
        }
    }
}
