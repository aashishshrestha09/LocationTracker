using SQLite;

namespace LocationTracker.Models
{
    /// <summary>
    /// Represents a single location data point stored in the SQLite database.
    /// Each record contains GPS coordinates, timestamp, and optional accuracy information.
    /// This class uses SQLite attributes for ORM (Object-Relational Mapping).
    /// </summary>
    [Table("locations")]
    public class LocationData
    {
        /// <summary>
        /// Gets or sets the unique identifier for the location record.
        /// Auto-increments with each new entry.
        /// </summary>
        [PrimaryKey, AutoIncrement]
        [Column("id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the latitude coordinate in decimal degrees.
        /// Range: -90 to +90 (negative values represent southern hemisphere).
        /// </summary>
        [Column("latitude")]
        public double Latitude { get; set; }

        /// <summary>
        /// Gets or sets the longitude coordinate in decimal degrees.
        /// Range: -180 to +180 (negative values represent western hemisphere).
        /// </summary>
        [Column("longitude")]
        public double Longitude { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the location was recorded.
        /// Stored as UTC to ensure consistency across time zones.
        /// </summary>
        [Column("timestamp")]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the accuracy of the location reading in meters.
        /// Lower values indicate more precise location data.
        /// Nullable to support older records without accuracy information.
        /// </summary>
        [Column("accuracy")]
        public double? Accuracy { get; set; }

        /// <summary>
        /// Initializes a new instance of the LocationData class.
        /// Sets the timestamp to current UTC time by default.
        /// </summary>
        public LocationData()
        {
            Timestamp = DateTime.UtcNow;
        }

        /// <summary>
        /// Returns a string representation of the location data.
        /// Useful for debugging and logging purposes.
        /// </summary>
        /// <returns>A formatted string with latitude, longitude, and timestamp</returns>
        public override string ToString()
        {
            return $"Location: ({Latitude:F6}, {Longitude:F6}) at {Timestamp:yyyy-MM-dd HH:mm:ss}";
        }
    }
}
