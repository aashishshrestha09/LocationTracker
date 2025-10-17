using Foundation;

namespace LocationTracker
{
    /// <summary>
    /// Main application delegate for Mac Catalyst platform.
    /// Handles application lifecycle events specific to Mac.
    /// </summary>
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        /// <summary>
        /// Creates the MAUI app instance for Mac Catalyst.
        /// </summary>
        /// <returns>The configured MAUI app</returns>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
