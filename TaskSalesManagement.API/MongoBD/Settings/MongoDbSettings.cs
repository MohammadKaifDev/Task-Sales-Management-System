// MongoDB/Settings/MongoDbSettings.cs
// Strongly-typed class that maps directly to the
// MongoDbSettings section inside appsettings.json.
// Injected using IOptions<MongoDbSettings> pattern.

namespace TaskSalesManagement.API.MongoDB.Settings
{
    public class MongoDbSettings
    {
       
        public string ConnectionString { get; set; } = string.Empty;

        // The database name inside MongoDB server
        public string DatabaseName { get; set; } = string.Empty;

        // Collection names (equivalent to table names in SQL)
        public string ActivityLogsCollection { get; set; } = string.Empty;
        public string ErrorLogsCollection { get; set; } = string.Empty;
        public string FeedbackCollection { get; set; } = string.Empty;
    }
}