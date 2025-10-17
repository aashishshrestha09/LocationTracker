using UIKit;

namespace LocationTracker
{
    /// <summary>
    /// Main entry point for the Mac Catalyst application.
    /// Bootstraps the application for macOS.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Main method - entry point for Mac Catalyst applications.
        /// </summary>
        /// <param name="args">Command line arguments</param>
        static void Main(string[] args)
        {
            // Start the Mac Catalyst application with our custom AppDelegate
            UIApplication.Main(args, null, typeof(AppDelegate));
        }
    }
}
