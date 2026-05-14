// DTOs/MongoDB/CreateFeedbackDto.cs
// Input DTO for POST /api/feedback
// UserId and UserName are extracted from JWT - not sent by client.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.MongoDB
{
    public class CreateFeedbackDto
    {
        [Required(ErrorMessage = "Category is required")]
        [RegularExpression("^(General|Task|Employee|Sales|Bug|Feature)$",
            ErrorMessage = "Category must be: General, Task, Employee, Sales, Bug, or Feature")]
        public string Category { get; set; } = "General";

        [Required(ErrorMessage = "Subject is required")]
        [MaxLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required")]
        [MaxLength(2000, ErrorMessage = "Message cannot exceed 2000 characters")]
        public string Message { get; set; } = string.Empty;

        public string? RelatedEntityType { get; set; }
        public string? RelatedEntityId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int? Rating { get; set; }
    }
}