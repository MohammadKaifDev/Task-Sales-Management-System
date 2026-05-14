// MongoDB/Interfaces/IActivityLogService.cs
// Contract for all activity and error logging operations.
// AuthService, GlobalExceptionMiddleware, and all
// controllers depend on this interface for logging.

using TaskSalesManagement.API.MongoDB.Models;

namespace TaskSalesManagement.API.MongoDB.Interfaces
{
    public interface IActivityLogService
    {
        // ─────────────────────────────────────────────
        // CORE WRITE
        // ─────────────────────────────────────────────
        Task LogActivityAsync(UserActivityLog log);
        Task LogErrorAsync(ErrorLog errorLog);

        // ─────────────────────────────────────────────
        // CONVENIENCE METHODS
        // Pre-built helpers used by services
        // ─────────────────────────────────────────────
        Task LogAuthActionAsync(
            string action,
            string? userId,
            string? userName,
            string? role,
            bool isSuccess,
            string description,
            string? errorMessage = null);

        Task LogEntityActionAsync(
            string action,
            string module,
            string? userId,
            string? userName,
            string entityType,
            string entityId,
            string description,
            bool isSuccess = true);

        Task LogExceptionAsync(
            Exception exception,
            string? requestPath = null,
            string? httpMethod = null,
            string? userId = null,
            string? ipAddress = null,
            string severity = "Error");

        // ─────────────────────────────────────────────
        // READ OPERATIONS
        // ─────────────────────────────────────────────
        Task<(IEnumerable<UserActivityLog> Logs, long TotalCount)>
            GetActivityLogsAsync(
                int pageNumber = 1,
                int pageSize = 20,
                string? userId = null,
                string? action = null,
                string? module = null,
                DateTime? from = null,
                DateTime? to = null);

        Task<(IEnumerable<ErrorLog> Logs, long TotalCount)>
            GetErrorLogsAsync(
                int pageNumber = 1,
                int pageSize = 20,
                bool? isResolved = null,
                string? severity = null,
                DateTime? from = null,
                DateTime? to = null);

        Task<IEnumerable<UserActivityLog>> GetUserActivityAsync(
            string userId, int limit = 50);

        Task<bool> ResolveErrorAsync(
            string errorId,
            string resolvedBy,
            string resolutionNotes);
    }
}