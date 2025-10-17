using LocationTracker.Models;

namespace LocationTracker.Services
{
    /// <summary>
    /// Interface defining the contract for database operations.
    /// Provides methods for CRUD operations on location data.
    /// </summary>
    public interface IDatabaseService
    {
        /// <summary>
        /// Initializes the database and creates necessary tables.
        /// Should be called before any database operations.
        /// </summary>
        /// <returns>A task representing the asynchronous operation</returns>
        Task InitializeDatabaseAsync();

        /// <summary>
        /// Saves a new location record to the database.
        /// </summary>
        /// <param name="location">The location data to save</param>
        /// <returns>A task representing the asynchronous operation with the number of rows affected</returns>
        Task<int> SaveLocationAsync(LocationData location);

        /// <summary>
        /// Retrieves all location records from the database.
        /// </summary>
        /// <returns>A task representing the asynchronous operation with a list of all locations</returns>
        Task<List<LocationData>> GetAllLocationsAsync();

        /// <summary>
        /// Retrieves location records within a specified time range.
        /// </summary>
        /// <param name="startTime">Start of the time range</param>
        /// <param name="endTime">End of the time range</param>
        /// <returns>A task representing the asynchronous operation with filtered locations</returns>
        Task<List<LocationData>> GetLocationsByTimeRangeAsync(DateTime startTime, DateTime endTime);

        /// <summary>
        /// Deletes all location records from the database.
        /// </summary>
        /// <returns>A task representing the asynchronous operation with the number of rows deleted</returns>
        Task<int> DeleteAllLocationsAsync();

        /// <summary>
        /// Gets the total count of location records in the database.
        /// </summary>
        /// <returns>A task representing the asynchronous operation with the count</returns>
        Task<int> GetLocationCountAsync();
    }
}
