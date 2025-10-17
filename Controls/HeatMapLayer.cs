using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Maps;
using LocationTracker.Models;

namespace LocationTracker.Controls
{
    /// <summary>
    /// Custom map element that renders a heat map overlay on the MAUI Map control.
    /// Visualizes location density using color gradients (cold to hot colors).
    /// Extends the map functionality to show areas of frequent visits.
    /// </summary>
    public class HeatMapLayer
    {
        private readonly Microsoft.Maui.Controls.Maps.Map _map;
        private readonly List<Circle> _circles = new();

        // Heat map color gradient from blue (cold) to red (hot)
        private static readonly Color[] HeatColors = new[]
        {
            Color.FromRgba(0, 0, 255, 100),      // Blue - lowest density
            Color.FromRgba(0, 255, 255, 120),    // Cyan
            Color.FromRgba(0, 255, 0, 140),      // Green
            Color.FromRgba(255, 255, 0, 160),    // Yellow
            Color.FromRgba(255, 165, 0, 180),    // Orange
            Color.FromRgba(255, 0, 0, 200)       // Red - highest density
        };

        /// <summary>
        /// Radius of each heat map point in meters.
        /// Determines the spread of influence for each location point.
        /// </summary>
        private const double HeatPointRadiusMeters = 50.0;

        /// <summary>
        /// Initializes a new instance of the HeatMapLayer class.
        /// </summary>
        /// <param name="map">The map control to overlay the heat map on</param>
        public HeatMapLayer(Microsoft.Maui.Controls.Maps.Map map)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
        }

        /// <summary>
        /// Updates the heat map visualization with new location data.
        /// Calculates density for each point and assigns appropriate colors.
        /// </summary>
        /// <param name="locations">Collection of location data points to visualize</param>
        public void UpdateHeatMap(List<LocationData> locations)
        {
            // Clear existing heat map elements
            ClearHeatMap();

            if (locations == null || locations.Count == 0)
            {
                return;
            }

            // Group nearby locations to calculate density
            var locationGroups = GroupNearbyLocations(locations);

            // Create circles for each location group
            foreach (var group in locationGroups)
            {
                var intensity = CalculateIntensity(group.Count, locationGroups.Max(g => g.Count));
                var color = GetHeatColor(intensity);

                var circle = new Circle
                {
                    Center = new Location(group.CenterLatitude, group.CenterLongitude),
                    Radius = new Distance(HeatPointRadiusMeters),
                    StrokeColor = color,
                    StrokeWidth = 2,
                    FillColor = color
                };

                _circles.Add(circle);
                _map.MapElements.Add(circle);
            }

            // Adjust map view to show all heat map points
            if (locationGroups.Count > 0)
            {
                CenterMapOnLocations(locations);
            }
        }

        /// <summary>
        /// Groups nearby locations together to calculate density hotspots.
        /// Uses spatial clustering based on proximity threshold.
        /// </summary>
        /// <param name="locations">List of all location points</param>
        /// <returns>Grouped locations with density information</returns>
        private List<LocationGroup> GroupNearbyLocations(List<LocationData> locations)
        {
            var groups = new List<LocationGroup>();
            const double proximityThresholdKm = 0.05; // 50 meters

            foreach (var location in locations)
            {
                // Find existing group within proximity
                var nearbyGroup = groups.FirstOrDefault(g =>
                    CalculateDistance(g.CenterLatitude, g.CenterLongitude,
                        location.Latitude, location.Longitude) < proximityThresholdKm);

                if (nearbyGroup != null)
                {
                    // Add to existing group and recalculate center
                    nearbyGroup.AddLocation(location);
                }
                else
                {
                    // Create new group
                    groups.Add(new LocationGroup(location));
                }
            }

            return groups;
        }

        /// <summary>
        /// Calculates the distance between two geographic coordinates using the Haversine formula.
        /// Returns distance in kilometers.
        /// </summary>
        /// <param name="lat1">Latitude of first point</param>
        /// <param name="lon1">Longitude of first point</param>
        /// <param name="lat2">Latitude of second point</param>
        /// <param name="lon2">Longitude of second point</param>
        /// <returns>Distance in kilometers</returns>
        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double earthRadiusKm = 6371.0;

            var dLat = DegreesToRadians(lat2 - lat1);
            var dLon = DegreesToRadians(lon2 - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }

        /// <summary>
        /// Converts degrees to radians for trigonometric calculations.
        /// </summary>
        /// <param name="degrees">Angle in degrees</param>
        /// <returns>Angle in radians</returns>
        private double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }

        /// <summary>
        /// Calculates the intensity value for a location group based on its density.
        /// Returns a value between 0.0 and 1.0.
        /// </summary>
        /// <param name="count">Number of locations in the group</param>
        /// <param name="maxCount">Maximum count across all groups</param>
        /// <returns>Normalized intensity value</returns>
        private double CalculateIntensity(int count, int maxCount)
        {
            if (maxCount == 0)
            {
                return 0.0;
            }

            return (double)count / maxCount;
        }

        /// <summary>
        /// Maps an intensity value to a heat map color.
        /// Uses color gradient from cold (blue) to hot (red).
        /// </summary>
        /// <param name="intensity">Intensity value between 0.0 and 1.0</param>
        /// <returns>Color representing the heat intensity</returns>
        private Color GetHeatColor(double intensity)
        {
            var index = (int)(intensity * (HeatColors.Length - 1));
            index = Math.Clamp(index, 0, HeatColors.Length - 1);
            return HeatColors[index];
        }

        /// <summary>
        /// Centers and zooms the map to show all location points.
        /// Calculates appropriate bounds and zoom level.
        /// </summary>
        /// <param name="locations">Locations to display</param>
        private void CenterMapOnLocations(List<LocationData> locations)
        {
            if (locations == null || locations.Count == 0)
            {
                return;
            }

            var minLat = locations.Min(l => l.Latitude);
            var maxLat = locations.Max(l => l.Latitude);
            var minLon = locations.Min(l => l.Longitude);
            var maxLon = locations.Max(l => l.Longitude);

            var centerLat = (minLat + maxLat) / 2;
            var centerLon = (minLon + maxLon) / 2;

            var latDelta = Math.Abs(maxLat - minLat);
            var lonDelta = Math.Abs(maxLon - minLon);

            // Add padding around the locations
            var distance = Math.Max(latDelta, lonDelta) * 111.32 * 1000 * 1.5; // Convert to meters with padding

            _map.MoveToRegion(MapSpan.FromCenterAndRadius(
                new Location(centerLat, centerLon),
                Distance.FromMeters(distance)));
        }

        /// <summary>
        /// Removes all heat map elements from the map.
        /// </summary>
        public void ClearHeatMap()
        {
            foreach (var circle in _circles)
            {
                _map.MapElements.Remove(circle);
            }
            _circles.Clear();
        }

        /// <summary>
        /// Helper class to group nearby locations and track their density.
        /// </summary>
        private class LocationGroup
        {
            public double CenterLatitude { get; private set; }
            public double CenterLongitude { get; private set; }
            public int Count { get; private set; }

            private double _totalLatitude;
            private double _totalLongitude;

            public LocationGroup(LocationData location)
            {
                _totalLatitude = location.Latitude;
                _totalLongitude = location.Longitude;
                Count = 1;
                UpdateCenter();
            }

            public void AddLocation(LocationData location)
            {
                _totalLatitude += location.Latitude;
                _totalLongitude += location.Longitude;
                Count++;
                UpdateCenter();
            }

            private void UpdateCenter()
            {
                CenterLatitude = _totalLatitude / Count;
                CenterLongitude = _totalLongitude / Count;
            }
        }
    }
}
