using Android.App;
using Android.Runtime;

namespace LocationTracker
{
    /// <summary>
    /// Main application class for Android.
    /// Entry point for the Android application lifecycle.
    /// </summary>
    [Application]
    public class MainApplication : MauiApplication
    {
        /// <summary>
        /// Initializes a new instance of the MainApplication class.
        /// </summary>
        /// <param name="handle">JNI handle for the native Android object</param>
        /// <param name="ownership">Ownership transfer mode</param>
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        /// <summary>
        /// Creates the MAUI app instance.
        /// </summary>
        /// <returns>The configured MAUI app</returns>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
