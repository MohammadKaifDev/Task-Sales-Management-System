// Middleware/GlobalExceptionMiddleware.cs
// Updated Phase 5: All unhandled exceptions are now
// written to MongoDB ErrorLogs collection automatically.

using System.Net;
using System.Security.Claims;
using System.Text.Json;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.MongoDB.Interfaces;

namespace TaskSalesManagement.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger,
            IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unhandled exception: {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                // ✅ Write to MongoDB ErrorLogs
                try
                {
                    var logService = context.RequestServices
                        .GetService<IActivityLogService>();

                    if (logService is not null)
                    {
                        var userId = context.User
                            .FindFirstValue(ClaimTypes.NameIdentifier);

                        await logService.LogExceptionAsync(
                            exception: ex,
                            requestPath: context.Request.Path,
                            httpMethod: context.Request.Method,
                            userId: userId,
                            ipAddress: context.Connection.RemoteIpAddress?.ToString(),
                            severity: "Error");
                    }
                }
                catch
                {
                    // Never let MongoDB logging hide the real error
                }

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, message) = ex switch
            {
                KeyNotFoundException =>
                    (HttpStatusCode.NotFound, ex.Message),
                ArgumentException or
                InvalidOperationException =>
                    (HttpStatusCode.BadRequest, ex.Message),
                UnauthorizedAccessException =>
                    (HttpStatusCode.Unauthorized, "You are not authorized."),
                _ =>
                    (HttpStatusCode.InternalServerError,
                     "An unexpected error occurred. Please try again.")
            };

            context.Response.StatusCode = (int)statusCode;

            var response = new ApiResponse<object>
            {
                Success = false,
                Message = message,
                StatusCode = (int)statusCode,
                Errors = _env.IsDevelopment()
                    ? new List<string> { ex.Message, ex.StackTrace ?? "" }
                    : new List<string> { message }
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response,
                    new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    }));
        }
    }

    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionMiddleware(
            this IApplicationBuilder app)
            => app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}