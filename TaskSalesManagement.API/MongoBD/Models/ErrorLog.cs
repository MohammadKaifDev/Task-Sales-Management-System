// MongoDB/Models/ErrorLog.cs
// Stores all exceptions and errors that occur in the API.
// Populated by GlobalExceptionMiddleware automatically.
// Separate from ActivityLog for cleaner querying and alerting.

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TaskSalesManagement.API.MongoDB.Models
{
    public class ErrorLog
    {
        // ─────────────────────────────────────────────
        // MongoDB Document ID
        // ─────────────────────────────────────────────
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // ─────────────────────────────────────────────
        // ERROR DETAILS
        // ─────────────────────────────────────────────
        public string ExceptionType { get; set; } = string.Empty; // "NullReferenceException"
        public string Message { get; set; } = string.Empty; // ex.Message
        public string? StackTrace { get; set; }                  // ex.StackTrace
        public string? InnerException { get; set; }                  // ex.InnerException

        // Severity: Critical | Error | Warning
        public string Severity { get; set; } = "Error";

        // ─────────────────────────────────────────────
        // REQUEST CONTEXT
        // ─────────────────────────────────────────────
        public string? RequestPath { get; set; }
        public string? HttpMethod { get; set; }
        public string? QueryString { get; set; }
        public string? UserId { get; set; }
        public string? IpAddress { get; set; }

        // ─────────────────────────────────────────────
        // RESOLUTION TRACKING
        // ─────────────────────────────────────────────
        public bool IsResolved { get; set; } = false;
        public string? ResolvedBy { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? ResolutionNotes { get; set; }

        // ─────────────────────────────────────────────
        // TIMESTAMP
        // ─────────────────────────────────────────────
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}