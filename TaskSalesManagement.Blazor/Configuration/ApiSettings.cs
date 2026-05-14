// Configuration/ApiSettings.cs
// Strongly-typed settings that map to appsettings.json.
// Injected wherever API base URL or client name is needed.

namespace TaskSalesManagement.Blazor.Configuration
{
    public class ApiSettings
    {
        // Base URL of the ASP.NET Core API
        // Example: https://localhost:7021/api/
        public string BaseUrl { get; set; } = string.Empty;

        // Named HttpClient identifier used in HttpClientFactory
        public string ClientName { get; set; } = "TaskSalesApiClient";

        // Request timeout in seconds
        public int TimeoutSeconds { get; set; } = 30;
    }

    public class AppSettings
    {
        public string AppName { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string TokenStorageKey { get; set; } = "auth_token";
        public string RefreshTokenStorageKey { get; set; } = "refresh_token";
        public string UserStorageKey { get; set; } = "current_user";
    }

    public class SyncfusionSettings
    {
        public string LicenseKey { get; set; } = string.Empty;
    }
}