// DTOs/MongoDB/ErrorLogResponseDto.cs
// Returned by GET /api/logs/errors

namespace TaskSalesManagement.API.DTOs.MongoDB
{
    public class ErrorLogResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string ExceptionType { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
        public string Severity { get; set; } = string.Empty;
        public string? RequestPath { get; set; }
        public string? HttpMethod { get; set; }
        public string? UserId { get; set; }
        public bool IsResolved { get; set; }
        public string? ResolvedBy { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? ResolutionNotes { get; set; }
        public DateTime Timestamp { get; set; }
    }
}