// MongoDB/Services/ActivityLogService.cs
// Full implementation of all logging operations.
// Key rule: logging must NEVER cause the API to fail.
// All log writes are wrapped in try-catch silently.

using MongoDB.Driver;
using TaskSalesManagement.API.MongoDB.Context;
using TaskSalesManagement.API.MongoDB.Interfaces;
using TaskSalesManagement.API.MongoDB.Models;

namespace TaskSalesManagement.API.MongoDB.Services
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly MongoDbContext _mongo;
        private readonly ILogger<ActivityLogService> _logger;

        public ActivityLogService(
            MongoDbContext mongo,
            ILogger<ActivityLogService> logger)
        {
            _mongo = mongo;
            _logger = logger;
        }

        // ─────────────────────────────────────────────
        // LOG ACTIVITY
        // Core method - inserts one document into MongoDB
        // ─────────────────────────────────────────────
        public async Task LogActivityAsync(UserActivityLog log)
        {
            try
            {
                log.Timestamp = DateTime.UtcNow;
                await _mongo.ActivityLogs.InsertOneAsync(log);
            }
            catch (Exception ex)
            {
                // Fallback to console - never crash the API
                _logger.LogError(ex,
                    "MongoDB write failed for ActivityLog. Action: {Action}",
                    log.Action);
            }
        }

        // ─────────────────────────────────────────────
        // LOG ERROR
        // ─────────────────────────────────────────────
        public async Task LogErrorAsync(ErrorLog errorLog)
        {
            try
            {
                errorLog.Timestamp = DateTime.UtcNow;
                await _mongo.ErrorLogs.InsertOneAsync(errorLog);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "MongoDB write failed for ErrorLog. Type: {Type}",
                    errorLog.ExceptionType);
            }
        }

        // ─────────────────────────────────────────────
        // LOG AUTH ACTION
        // Used by AuthService for login, register, logout
        // ─────────────────────────────────────────────
        public async Task LogAuthActionAsync(
            string action,
            string? userId,
            string? userName,
            string? role,
            bool isSuccess,
            string description,
            string? errorMessage = null)
        {
            await LogActivityAsync(new UserActivityLog
            {
                UserId = userId,
                UserName = userName,
                UserRole = role,
                Action = action,
                Module = "Auth",
                Description = description,
                IsSuccess = isSuccess,
                ErrorMessage = errorMessage,
                Timestamp = DateTime.UtcNow
            });
        }

        // ─────────────────────────────────────────────
        // LOG ENTITY ACTION
        // Used by Task / Employee / Sale services
        // ─────────────────────────────────────────────
        public async Task LogEntityActionAsync(
            string action,
            string module,
            string? userId,
            string? userName,
            string entityType,
            string entityId,
            string description,
            bool isSuccess = true)
        {
            await LogActivityAsync(new UserActivityLog
            {
                UserId = userId,
                UserName = userName,
                Action = action,
                Module = module,
                Description = description,
                EntityType = entityType,
                EntityId = entityId,
                IsSuccess = isSuccess,
                Timestamp = DateTime.UtcNow
            });
        }

        // ─────────────────────────────────────────────
        // LOG EXCEPTION
        // Called by GlobalExceptionMiddleware
        // ─────────────────────────────────────────────
        public async Task LogExceptionAsync(
            Exception exception,
            string? requestPath = null,
            string? httpMethod = null,
            string? userId = null,
            string? ipAddress = null,
            string severity = "Error")
        {
            await LogErrorAsync(new ErrorLog
            {
                ExceptionType = exception.GetType().Name,
                Message = exception.Message,
                StackTrace = exception.StackTrace,
                InnerException = exception.InnerException?.Message,
                Severity = severity,
                RequestPath = requestPath,
                HttpMethod = httpMethod,
                UserId = userId,
                IpAddress = ipAddress,
                IsResolved = false,
                Timestamp = DateTime.UtcNow
            });
        }

        // ─────────────────────────────────────────────
        // GET ACTIVITY LOGS (paginated + filtered)
        // ─────────────────────────────────────────────
        public async Task<(IEnumerable<UserActivityLog> Logs, long TotalCount)>
            GetActivityLogsAsync(
                int pageNumber = 1,
                int pageSize = 20,
                string? userId = null,
                string? action = null,
                string? module = null,
                DateTime? from = null,
                DateTime? to = null)
        {
            // Build filter dynamically using MongoDB Builders
            var fb = Builders<UserActivityLog>.Filter;
            var filter = fb.Empty;

            if (!string.IsNullOrEmpty(userId))
                filter &= fb.Eq(x => x.UserId, userId);

            if (!string.IsNullOrEmpty(action))
                filter &= fb.Eq(x => x.Action, action);

            if (!string.IsNullOrEmpty(module))
                filter &= fb.Eq(x => x.Module, module);

            if (from.HasValue)
                filter &= fb.Gte(x => x.Timestamp, from.Value);

            if (to.HasValue)
                filter &= fb.Lte(x => x.Timestamp, to.Value);

            var totalCount = await _mongo.ActivityLogs.CountDocumentsAsync(filter);

            var logs = await _mongo.ActivityLogs
                .Find(filter)
                .Sort(Builders<UserActivityLog>.Sort.Descending(x => x.Timestamp))
                .Skip((pageNumber - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();

            return (logs, totalCount);
        }

        // ─────────────────────────────────────────────
        // GET ERROR LOGS (paginated + filtered)
        // ─────────────────────────────────────────────
        public async Task<(IEnumerable<ErrorLog> Logs, long TotalCount)>
            GetErrorLogsAsync(
                int pageNumber = 1,
                int pageSize = 20,
                bool? isResolved = null,
                string? severity = null,
                DateTime? from = null,
                DateTime? to = null)
        {
            var fb = Builders<ErrorLog>.Filter;
            var filter = fb.Empty;

            if (isResolved.HasValue)
                filter &= fb.Eq(x => x.IsResolved, isResolved.Value);

            if (!string.IsNullOrEmpty(severity))
                filter &= fb.Eq(x => x.Severity, severity);

            if (from.HasValue)
                filter &= fb.Gte(x => x.Timestamp, from.Value);

            if (to.HasValue)
                filter &= fb.Lte(x => x.Timestamp, to.Value);

            var totalCount = await _mongo.ErrorLogs.CountDocumentsAsync(filter);

            var logs = await _mongo.ErrorLogs
                .Find(filter)
                .Sort(Builders<ErrorLog>.Sort.Descending(x => x.Timestamp))
                .Skip((pageNumber - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();

            return (logs, totalCount);
        }

        // ─────────────────────────────────────────────
        // GET USER ACTIVITY HISTORY
        // ─────────────────────────────────────────────
        public async Task<IEnumerable<UserActivityLog>> GetUserActivityAsync(
            string userId, int limit = 50)
        {
            return await _mongo.ActivityLogs
                .Find(x => x.UserId == userId)
                .Sort(Builders<UserActivityLog>.Sort.Descending(x => x.Timestamp))
                .Limit(limit)
                .ToListAsync();
        }

        // ─────────────────────────────────────────────
        // RESOLVE ERROR LOG
        // Admin marks an error as investigated and fixed
        // ─────────────────────────────────────────────
        public async Task<bool> ResolveErrorAsync(
            string errorId,
            string resolvedBy,
            string resolutionNotes)
        {
            var filter = Builders<ErrorLog>.Filter.Eq(x => x.Id, errorId);

            // $set updates only specified fields - does not replace document
            var update = Builders<ErrorLog>.Update
                .Set(x => x.IsResolved, true)
                .Set(x => x.ResolvedBy, resolvedBy)
                .Set(x => x.ResolvedAt, DateTime.UtcNow)
                .Set(x => x.ResolutionNotes, resolutionNotes);

            var result = await _mongo.ErrorLogs.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }
    }
}