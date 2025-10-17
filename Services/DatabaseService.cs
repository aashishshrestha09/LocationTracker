using SQLite;
using LocationTracker.Models;

namespace LocationTracker.Services
{
    /// <summary>
    /// Implementation of IDatabaseService that manages SQLite database operations.
    /// Provides thread-safe access to location data storage.
    /// Uses async/await pattern for non-blocking database operations.
    /// </summary>
    public class DatabaseService : IDatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        /// <summary>
        /// Gets the database file path based on the platform.
        /// Database is stored in the application's local data directory.
        /// </summary>
        private string DatabasePath => 
            Path.Combine(FileSystem.AppDataDirectory, "locationtracker.db3");

        /// <summary>
        /// Initializes the database connection and creates tables if they don't exist.
        /// This method is idempotent and safe to call multiple times.
        /// </summary>
        /// <returns>A task representing the asynchronous initialization operation</returns>
        public async Task InitializeDatabaseAsync()
        {
            if (_database != null)
            {
                return; // Already initialized
            }

            await _semaphore.WaitAsync();
            try
            {
                if (_database == null)
                {
                    // Create database connection with default options
                    _database = new SQLiteAsyncConnection(DatabasePath, 
                        SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache);

                    // Create the LocationData table if it doesn't exist
                    await _database.CreateTableAsync<LocationData>();
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// Saves a location record to the database.
        /// Ensures database is initialized before saving.
        /// </summary>
        /// <param name="location">The location data to persist</param>
        /// <returns>The number of rows affected (should be 1 on success)</returns>
        public async Task<int> SaveLocationAsync(LocationData location)
        {
            await InitializeDatabaseAsync();
            
            if (_database == null)
            {
                throw new InvalidOperationException("Database not initialized");
            }

            // Insert the location record into the database
            return await _database.InsertAsync(location);
        }

        /// <summary>
        /// Retrieves all location records from the database.
        /// Results are ordered by timestamp in descending order (newest first).
        /// </summary>
        /// <returns>A list of all location records</returns>
        public async Task<List<LocationData>> GetAllLocationsAsync()
        {
            await InitializeDatabaseAsync();
            
            if (_database == null)
            {
                throw new InvalidOperationException("Database not initialized");
            }

            // Query all records ordered by timestamp
            return await _database.Table<LocationData>()
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves location records within a specific time range.
        /// Useful for filtering data for specific dates or periods.
        /// </summary>
        /// <param name="startTime">The start of the time range (inclusive)</param>
        /// <param name="endTime">The end of the time range (inclusive)</param>
        /// <returns>A filtered list of location records</returns>
        public async Task<List<LocationData>> GetLocationsByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            await InitializeDatabaseAsync();
            
            if (_database == null)
            {
                throw new InvalidOperationException("Database not initialized");
            }

            // Query records within the specified time range
            return await _database.Table<LocationData>()
                .Where(l => l.Timestamp >= startTime && l.Timestamp <= endTime)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        /// <summary>
        /// Deletes all location records from the database.
        /// Use with caution as this operation cannot be undone.
        /// </summary>
        /// <returns>The number of rows deleted</returns>
        public async Task<int> DeleteAllLocationsAsync()
        {
            await InitializeDatabaseAsync();
            
            if (_database == null)
            {
                throw new InvalidOperationException("Database not initialized");
            }

            // Delete all records from the locations table
            return await _database.DeleteAllAsync<LocationData>();
        }

        /// <summary>
        /// Gets the total count of location records in the database.
        /// Useful for displaying statistics and monitoring storage usage.
        /// </summary>
        /// <returns>The total number of location records</returns>
        public async Task<int> GetLocationCountAsync()
        {
            await InitializeDatabaseAsync();
            
            if (_database == null)
            {
                throw new InvalidOperationException("Database not initialized");
            }

            // Count all records in the locations table
            return await _database.Table<LocationData>().CountAsync();
        }
    }
}
