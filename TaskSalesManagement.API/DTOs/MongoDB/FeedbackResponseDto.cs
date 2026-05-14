// DTOs/MongoDB/FeedbackResponseDto.cs
// Returned on GET /api/feedback responses.

namespace TaskSalesManagement.API.DTOs.MongoDB
{
    public class FeedbackResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? RelatedEntityType { get; set; }
        public string? RelatedEntityId { get; set; }
        public int? Rating { get; set; }
        public string Sentiment { get; set; } = string.Empty;
        public bool IsReviewed { get; set; }
        public string? AdminResponse { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}