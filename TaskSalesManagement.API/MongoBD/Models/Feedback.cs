// MongoDB/Models/Feedback.cs
// Stores user-submitted feedback about the system, tasks, or sales.
// MongoDB is ideal here because feedback is unstructured
// and high-volume with no relational requirements.

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TaskSalesManagement.API.MongoDB.Models
{
    public class Feedback
    {
        // ─────────────────────────────────────────────
        // MongoDB Document ID
        // ─────────────────────────────────────────────
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // ─────────────────────────────────────────────
        // WHO submitted the feedback
        // ─────────────────────────────────────────────
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? Email { get; set; }

        // ─────────────────────────────────────────────
        // FEEDBACK CONTENT
        // ─────────────────────────────────────────────
        // Category: General | Task | Employee | Sales | Bug | Feature
        public string Category { get; set; } = "General";
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        // ─────────────────────────────────────────────
        // RELATED ENTITY (optional)
        // ─────────────────────────────────────────────
        public string? RelatedEntityType { get; set; } // "Task", "Sale"
        public string? RelatedEntityId { get; set; } // The entity's ID

        // ─────────────────────────────────────────────
        // RATING & SENTIMENT
        // ─────────────────────────────────────────────
        public int? Rating { get; set; }          // 1 to 5 stars
        public string Sentiment { get; set; } = "Neutral"; // Positive|Neutral|Negative

        // ─────────────────────────────────────────────
        // ADMIN REVIEW
        // ─────────────────────────────────────────────
        public bool IsReviewed { get; set; } = false;
        public string? AdminResponse { get; set; }
        public DateTime? ReviewedAt { get; set; }

        // ─────────────────────────────────────────────
        // TIMESTAMPS
        // ─────────────────────────────────────────────
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? UpdatedDate { get; set; }
    }
}