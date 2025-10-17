using Android.App;
using Android.Content.PM;
using Android.OS;

namespace LocationTracker
{
    /// <summary>
    /// Main activity for the Android platform.
    /// Configures the Android-specific app settings and permissions.
    /// </summary>
    [Activity(Theme = "@style/Maui.SplashTheme", 
              MainLauncher = true, 
              ConfigurationChanges = ConfigChanges.ScreenSize | 
                                    ConfigChanges.Orientation | 
                                    ConfigChanges.UiMode | 
                                    ConfigChanges.ScreenLayout | 
                                    ConfigChanges.SmallestScreenSize | 
                                    ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        /// <summary>
        /// Called when the activity is starting.
        /// Initializes the platform-specific components.
        /// </summary>
        /// <param name="savedInstanceState">Previously saved state, if any</param>
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            
            // Request location permissions at startup
            RequestLocationPermissions();
        }

        /// <summary>
        /// Requests necessary location permissions from the user.
        /// Required for Android 6.0 (API 23) and above.
        /// </summary>
        private void RequestLocationPermissions()
        {
            // The actual permission request will be handled by .NET MAUI's Permissions API
            // This is just a placeholder for any additional Android-specific initialization
        }
    }
}
