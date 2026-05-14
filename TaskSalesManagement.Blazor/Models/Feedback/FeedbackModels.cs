// Models/Feedback/FeedbackModels.cs
// DTOs for Feedback module - match backend MongoDB Feedback DTOs.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.Blazor.Models.Feedback
{
    // ── FEEDBACK RESPONSE (from API) ──────────────────────────
    public class FeedbackResponse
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

    // ── CREATE FEEDBACK ───────────────────────────────────────
    public class CreateFeedbackRequest
    {
        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = "General";

        [Required(ErrorMessage = "Subject is required")]
        [MaxLength(200, ErrorMessage = "Subject max 200 characters")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required")]
        [MaxLength(2000, ErrorMessage = "Message max 2000 characters")]
        public string Message { get; set; } = string.Empty;

        public string? RelatedEntityType { get; set; }
        public string? RelatedEntityId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be 1 to 5")]
        public int? Rating { get; set; }
    }

    // ── FEEDBACK CATEGORIES ───────────────────────────────────
    public static class FeedbackCategories
    {
        public static List<string> All => new()
        {
            "General", "Task", "Employee", "Sales", "Bug", "Feature"
        };
    }
}