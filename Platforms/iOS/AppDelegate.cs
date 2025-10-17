using Foundation;

namespace LocationTracker
{
    /// <summary>
    /// Main application delegate for iOS and Mac Catalyst platforms.
    /// Handles application lifecycle events and creates the MAUI app instance.
    /// </summary>
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        /// <summary>
        /// Creates the MAUI app instance for iOS/Mac Catalyst.
        /// </summary>
        /// <returns>The configured MAUI app</returns>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
