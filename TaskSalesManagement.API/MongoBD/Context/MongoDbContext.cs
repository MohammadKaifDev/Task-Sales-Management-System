// MongoDB/Context/MongoDbContext.cs
// Added startup validation in Phase 5 fix.
// Now throws a clear descriptive error if any setting is missing
// instead of the cryptic "Value cannot be empty" MongoDB error.

using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TaskSalesManagement.API.MongoDB.Models;
using TaskSalesManagement.API.MongoDB.Settings;

namespace TaskSalesManagement.API.MongoDB.Context
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;
        private readonly MongoDbSettings _settings;

        public MongoDbContext(IOptions<MongoDbSettings> options)
        {
            _settings = options.Value;

            // ─────────────────────────────────────────────
            // STARTUP VALIDATION
            // Throws a clear error immediately if appsettings.json
            // is missing or has empty MongoDbSettings values.
            // ─────────────────────────────────────────────
            ValidateSettings(_settings);

            // Create MongoDB client and get database
            var client = new MongoClient(_settings.ConnectionString);
            _database = client.GetDatabase(_settings.DatabaseName);

            // Create indexes on startup
            CreateIndexesAsync().GetAwaiter().GetResult();
        }

        // ─────────────────────────────────────────────
        // COLLECTIONS
        // ─────────────────────────────────────────────
        public IMongoCollection<UserActivityLog> ActivityLogs =>
            _database.GetCollection<UserActivityLog>(_settings.ActivityLogsCollection);

        public IMongoCollection<ErrorLog> ErrorLogs =>
            _database.GetCollection<ErrorLog>(_settings.ErrorLogsCollection);

        public IMongoCollection<Feedback> Feedback =>
            _database.GetCollection<Feedback>(_settings.FeedbackCollection);

        public IMongoDatabase Database => _database;

        // ─────────────────────────────────────────────
        // SETTINGS VALIDATION
        // Gives you a clear error message pointing to
        // exactly which setting is missing or empty.
        // ─────────────────────────────────────────────
        private static void ValidateSettings(MongoDbSettings settings)
        {
            if (string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new InvalidOperationException(
                    "MongoDbSettings.ConnectionString is empty. " +
                    "Check appsettings.json → MongoDbSettings → ConnectionString");

            if (string.IsNullOrWhiteSpace(settings.DatabaseName))
                throw new InvalidOperationException(
                    "MongoDbSettings.DatabaseName is empty. " +
                    "Check appsettings.json → MongoDbSettings → DatabaseName");

            if (string.IsNullOrWhiteSpace(settings.ActivityLogsCollection))
                throw new InvalidOperationException(
                    "MongoDbSettings.ActivityLogsCollection is empty. " +
                    "Check appsettings.json → MongoDbSettings → ActivityLogsCollection");

            if (string.IsNullOrWhiteSpace(settings.ErrorLogsCollection))
                throw new InvalidOperationException(
                    "MongoDbSettings.ErrorLogsCollection is empty. " +
                    "Check appsettings.json → MongoDbSettings → ErrorLogsCollection");

            if (string.IsNullOrWhiteSpace(settings.FeedbackCollection))
                throw new InvalidOperationException(
                    "MongoDbSettings.FeedbackCollection is empty. " +
                    "Check appsettings.json → MongoDbSettings → FeedbackCollection");
        }

        // ─────────────────────────────────────────────
        // CREATE INDEXES
        // ─────────────────────────────────────────────
        private async Task CreateIndexesAsync()
        {
            // ActivityLogs indexes
            await ActivityLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<UserActivityLog>(
                    Builders<UserActivityLog>.IndexKeys.Ascending(x => x.UserId)));

            await ActivityLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<UserActivityLog>(
                    Builders<UserActivityLog>.IndexKeys.Ascending(x => x.Action)));

            await ActivityLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<UserActivityLog>(
                    Builders<UserActivityLog>.IndexKeys.Descending(x => x.Timestamp)));

            await ActivityLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<UserActivityLog>(
                    Builders<UserActivityLog>.IndexKeys.Ascending(x => x.Module)));

            // ErrorLogs indexes
            await ErrorLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<ErrorLog>(
                    Builders<ErrorLog>.IndexKeys.Descending(x => x.Timestamp)));

            await ErrorLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<ErrorLog>(
                    Builders<ErrorLog>.IndexKeys.Ascending(x => x.IsResolved)));

            await ErrorLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<ErrorLog>(
                    Builders<ErrorLog>.IndexKeys.Ascending(x => x.Severity)));

            // Feedback indexes
            await Feedback.Indexes.CreateOneAsync(
                new CreateIndexModel<Feedback>(
                    Builders<Feedback>.IndexKeys.Ascending(x => x.UserId)));

            await Feedback.Indexes.CreateOneAsync(
                new CreateIndexModel<Feedback>(
                    Builders<Feedback>.IndexKeys.Ascending(x => x.Category)));

            await Feedback.Indexes.CreateOneAsync(
                new CreateIndexModel<Feedback>(
                    Builders<Feedback>.IndexKeys.Ascending(x => x.IsReviewed)));
        }
    }
}