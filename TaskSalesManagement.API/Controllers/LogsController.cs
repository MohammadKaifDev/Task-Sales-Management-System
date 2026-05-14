// Controllers/LogsController.cs
// Admin-only read access to MongoDB activity and error logs.

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.DTOs.MongoDB;
using TaskSalesManagement.API.MongoDB.Interfaces;
using TaskSalesManagement.API.MongoDB.Models;

namespace TaskSalesManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize(Roles = "Admin")]
    public class LogsController : ControllerBase
    {
        private readonly IActivityLogService _logService;

        public LogsController(IActivityLogService logService)
        {
            _logService = logService;
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/logs/activity
        // ─────────────────────────────────────────────────────────
        [HttpGet("activity")]
        public async Task<ActionResult<ApiResponse<object>>> GetActivityLogs(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? userId = null,
            [FromQuery] string? action = null,
            [FromQuery] string? module = null,
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null)
        {
            var (logs, totalCount) = await _logService.GetActivityLogsAsync(
                pageNumber, pageSize, userId, action, module, from, to);

            var result = new
            {
                Items = logs.Select(MapToActivityDto),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return Ok(ApiResponse<object>.SuccessResponse(
                result, $"Retrieved {totalCount} activity logs."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/logs/errors
        // ─────────────────────────────────────────────────────────
        [HttpGet("errors")]
        public async Task<ActionResult<ApiResponse<object>>> GetErrorLogs(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] bool? isResolved = null,
            [FromQuery] string? severity = null,
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null)
        {
            var (logs, totalCount) = await _logService.GetErrorLogsAsync(
                pageNumber, pageSize, isResolved, severity, from, to);

            var result = new
            {
                Items = logs.Select(MapToErrorDto),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return Ok(ApiResponse<object>.SuccessResponse(
                result, $"Retrieved {totalCount} error logs."));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/logs/my-activity
        // Any authenticated user sees their own history
        // ─────────────────────────────────────────────────────────
        [HttpGet("my-activity")]
        [Authorize] // Override Admin-only for this endpoint
        public async Task<ActionResult<ApiResponse<IEnumerable<ActivityLogResponseDto>>>>
            GetMyActivity([FromQuery] int limit = 50)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(
                    ApiResponse<IEnumerable<ActivityLogResponseDto>>.FailureResponse(
                        "Invalid token.", 401));

            var logs = await _logService.GetUserActivityAsync(userId, limit);

            return Ok(ApiResponse<IEnumerable<ActivityLogResponseDto>>.SuccessResponse(
                logs.Select(MapToActivityDto),
                "Your activity history retrieved successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // PATCH: api/logs/errors/{id}/resolve
        // ─────────────────────────────────────────────────────────
        [HttpPatch("errors/{id}/resolve")]
        public async Task<ActionResult<ApiResponse>> ResolveError(
            string id, [FromBody] ResolveErrorDto dto)
        {
            var resolvedBy = User.FindFirstValue(ClaimTypes.Name) ?? "Admin";

            var result = await _logService.ResolveErrorAsync(
                id, resolvedBy, dto.ResolutionNotes);

            if (!result)
                return NotFound(ApiResponse.FailureResponse(
                    $"Error log '{id}' not found.", 404));

            return Ok(ApiResponse.SuccessNoData("Error log marked as resolved."));
        }

        // ─────────────────────────────────────────────
        // MAPPERS
        // ─────────────────────────────────────────────
        private static ActivityLogResponseDto MapToActivityDto(UserActivityLog l) =>
            new()
            {
                Id = l.Id ?? string.Empty,
                UserId = l.UserId,
                UserName = l.UserName,
                UserRole = l.UserRole,
                Action = l.Action,
                Module = l.Module,
                Description = l.Description,
                EntityType = l.EntityType,
                EntityId = l.EntityId,
                HttpMethod = l.HttpMethod,
                RequestPath = l.RequestPath,
                StatusCode = l.StatusCode,
                IsSuccess = l.IsSuccess,
                ErrorMessage = l.ErrorMessage,
                Timestamp = l.Timestamp
            };

        private static ErrorLogResponseDto MapToErrorDto(ErrorLog l) =>
            new()
            {
                Id = l.Id ?? string.Empty,
                ExceptionType = l.ExceptionType,
                Message = l.Message,
                StackTrace = l.StackTrace,
                Severity = l.Severity,
                RequestPath = l.RequestPath,
                HttpMethod = l.HttpMethod,
                UserId = l.UserId,
                IsResolved = l.IsResolved,
                ResolvedBy = l.ResolvedBy,
                ResolvedAt = l.ResolvedAt,
                ResolutionNotes = l.ResolutionNotes,
                Timestamp = l.Timestamp
            };
    }

    public class ResolveErrorDto
    {
        public string ResolutionNotes { get; set; } = string.Empty;
    }
}