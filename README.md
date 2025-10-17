# Location Tracker - .NET MAUI Application

A comprehensive location tracking application built with C# and .NET MAUI that saves user locations to an SQLite database and displays them as an interactive heat map.

## Project Overview

This application tracks user locations using GPS and visualizes movement patterns through a heat map overlay on an interactive map. Location data is persistently stored in a local SQLite database for analysis and visualization.

## Features

- **Real-time Location Tracking**: Continuously track user location with configurable update intervals
- **Heat Map Visualization**: Display location data as a heat map with color intensity based on visit frequency and duration
- **SQLite Database**: Persistent storage of location data with Entity Framework Core
- **MVVM Architecture**: Clean separation of concerns using the MVVM pattern with CommunityToolkit.Mvvm
- **Cross-Platform**: Supports both Android and iOS platforms
- **Permission Management**: Automatic handling of location permissions
- **Interactive Controls**: Start/stop tracking, clear data, adjust update intervals
- **Error Handling**: Comprehensive error handling with user-friendly notifications

## Architecture

### Project Structure

```
LocationTracker/
├── Models/
│   └── LocationData.cs            # Data model for location points
├── Services/
│   ├── ILocationTrackingService.cs    # Location service interface
│   ├── LocationTrackingService.cs     # Location tracking implementation
│   ├── IDatabaseService.cs            # Database service interface
│   ├── DatabaseService.cs             # Database operations implementation
│   ├── IPermissionService.cs          # Permission service interface
│   └── PermissionService.cs           # Permission management implementation
├── ViewModels/
│   └── MainViewModel.cs           # MVVM view model
├── Views/
│   ├── MainPage.xaml              # Main UI layout
│   └── MainPage.xaml.cs           # Code-behind
├── Controls/
│   └── HeatMapLayer.cs            # Custom heat map control
├── Platforms/
│   ├── Android/                   # Android-specific configurations
│   └── iOS/                       # iOS-specific configurations
└── Resources/                     # App resources and styles
```

### Key Technologies

- **C# & .NET MAUI**: Core application framework
- **Entity Framework Core**: Database ORM with SQLite provider
- **MAUI Essentials**: Location services and permissions
- **Microsoft.Maui.Controls.Maps**: Map visualization
- **CommunityToolkit.Mvvm**: MVVM implementation helpers

## Getting Started

### Prerequisites

- Visual Studio 2022 (17.8 or later) with MAUI workload
- .NET 9.0 SDK
- Android SDK (for Android development)
- Xcode (for iOS development on Mac)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/aashishshrestha09/LocationTracker.git
   cd LocationTracker
   ```

2. Open the solution in Visual Studio:

   ```bash
   start LocationTracker.sln
   ```

3. Restore NuGet packages:

   ```bash
   dotnet restore
   ```

4. Configure Google Maps API Key (for Android):

   - Get an API key from [Google Cloud Console](https://console.cloud.google.com/)
   - Enable "Maps SDK for Android" in your Google Cloud project
   - Update `Platforms/Android/AndroidManifest.xml`:
     ```xml
     <application ...>
         <meta-data android:name="com.google.android.geo.API_KEY"
                    android:value="YOUR_ACTUAL_API_KEY_HERE" />
     </application>
     ```
   - **Note**: The app will run without the API key but maps won't display properly

5. Build and run the application:
   ```bash
   dotnet build
   dotnet build -t:Run -f net9.0-android
   ```

## Usage

### Starting Location Tracking

1. Launch the application
2. Grant location permissions when prompted
3. Tap "Start Tracking" to begin location collection
4. Adjust the update interval using the slider (5-300 seconds)

### Viewing Heat Map

- The map automatically displays location points as colored pins
- Green indicates low activity, yellow medium, and red high activity
- Toggle heat map visibility using the switch control
- Tap on pins to view visit count and duration information

### Managing Data

- Use "Clear Data" to remove all stored location points
- The status panel shows current location and total point count
- Location data persists between app sessions

## Privacy & Permissions

### Android Permissions

- `ACCESS_FINE_LOCATION`: High-accuracy GPS location
- `ACCESS_COARSE_LOCATION`: Network-based location
- `ACCESS_BACKGROUND_LOCATION`: Background location tracking
- `INTERNET`: Map data and tiles

### iOS Permissions

- `NSLocationWhenInUseUsageDescription`: Location access during app use
- `NSLocationAlwaysAndWhenInUseUsageDescription`: Continuous location access

## Database Schema

### LocationPoint Table

| Column          | Type    | Description                  |
| --------------- | ------- | ---------------------------- |
| Id              | INTEGER | Primary key (auto-increment) |
| Latitude        | REAL    | GPS latitude coordinate      |
| Longitude       | REAL    | GPS longitude coordinate     |
| Timestamp       | TEXT    | UTC timestamp of location    |
| Accuracy        | REAL    | Location accuracy in meters  |
| Altitude        | REAL    | Altitude above sea level     |
| Heading         | REAL    | Direction of travel          |
| Speed           | REAL    | Speed in m/s                 |
| VisitCount      | INTEGER | Number of visits to location |
| DurationSeconds | REAL    | Time spent at location       |
| Notes           | TEXT    | Optional metadata            |

## Heat Map Algorithm

The heat map visualization uses the following approach:

1. **Location Grouping**: Nearby locations (within 50m) are grouped together
2. **Intensity Calculation**: Based on visit count (60%) and duration (40%)
3. **Color Mapping**:
   - Green (0-33%): Low activity
   - Yellow (33-66%): Medium activity
   - Red (66-100%): High activity
4. **Pin Clustering**: Reduces visual clutter while preserving data integrity

## Testing

### Simulator Testing

For testing in simulators:

#### Android Emulator

1. Use extended controls to set custom GPS coordinates
2. Create GPX files for location simulation
3. Test various accuracy scenarios

#### iOS Simulator

1. Use Debug → Location menu for preset locations
2. Create custom location sequences
3. Test permission flows

## Troubleshooting

### Common Issues

**Location not updating:**

- Verify location permissions are granted
- Check that location services are enabled
- Ensure network connectivity for map tiles

**Heat map not displaying:**

- Toggle heat map switch off and on
- Verify location points exist in database
- Check map zoom level and region

**Database errors:**

- Check write permissions to app data folder
- Verify SQLite package installation
- Clear app data if corruption suspected
