using UIKit;

namespace LocationTracker
{
    /// <summary>
    /// Main entry point for the iOS application.
    /// Bootstraps the application and starts the UI.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Main method - entry point for iOS applications.
        /// This is the first managed code that runs when the app starts.
        /// </summary>
        /// <param name="args">Command line arguments</param>
        static void Main(string[] args)
        {
            // Start the iOS application with our custom AppDelegate
            UIApplication.Main(args, null, typeof(AppDelegate));
        }
    }
}
