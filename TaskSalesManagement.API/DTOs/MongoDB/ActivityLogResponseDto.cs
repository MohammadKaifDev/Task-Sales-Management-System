// DTOs/MongoDB/ActivityLogResponseDto.cs
// Returned by GET /api/logs/activity

namespace TaskSalesManagement.API.DTOs.MongoDB
{
    public class ActivityLogResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserRole { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Module { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? EntityType { get; set; }
        public string? EntityId { get; set; }
        public string? HttpMethod { get; set; }
        public string? RequestPath { get; set; }
        public int? StatusCode { get; set; }
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime Timestamp { get; set; }
    }
}