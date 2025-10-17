namespace LocationTracker
{
    /// <summary>
    /// Main application class that initializes the .NET MAUI application.
    /// Handles application lifecycle events and sets up the main page.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Initializes a new instance of the App class.
        /// Sets up the application shell and main window.
        /// </summary>
        public App()
        {
            InitializeComponent();

            // Set the main page to AppShell which provides navigation structure
            MainPage = new AppShell();
        }
    }
}
