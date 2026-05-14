// MongoDB/Models/UserActivityLog.cs
// Stores every important action performed in the system.
// Examples: UserLoggedIn, TaskCreated, SaleDeleted, EmployeeUpdated
// Each action creates one document in the ActivityLogs collection.

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TaskSalesManagement.API.MongoDB.Models
{
    public class UserActivityLog
    {
        // ─────────────────────────────────────────────
        // MongoDB Document ID
        // BsonId     = maps to _id field in MongoDB
        // ObjectId   = MongoDB's unique identifier type
        // ─────────────────────────────────────────────
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // ─────────────────────────────────────────────
        // WHO performed the action
        // ─────────────────────────────────────────────
        public string? UserId { get; set; }   // GUID from AspNetUsers
        public string? UserName { get; set; }   // Full name for easy reading
        public string? UserRole { get; set; }   // Admin or User

        // ─────────────────────────────────────────────
        // WHAT action was performed
        // ─────────────────────────────────────────────
        public string Action { get; set; } = string.Empty; // "UserLoggedIn"
        public string Module { get; set; } = string.Empty; // "Auth","Tasks","Sales"
        public string Description { get; set; } = string.Empty; // Human-readable detail

        // ─────────────────────────────────────────────
        // WHICH entity was affected
        // ─────────────────────────────────────────────
        public string? EntityType { get; set; }  // "Task", "Sale", "Employee"
        public string? EntityId { get; set; }  // The ID of affected record

        // ─────────────────────────────────────────────
        // HTTP REQUEST CONTEXT
        // ─────────────────────────────────────────────
        public string? HttpMethod { get; set; }  // GET, POST, PUT, DELETE
        public string? RequestPath { get; set; }  // /api/tasks/5
        public int? StatusCode { get; set; }  // 200, 201, 400, 404
        public string? IpAddress { get; set; }  // Client IP address

        // ─────────────────────────────────────────────
        // OUTCOME
        // ─────────────────────────────────────────────
        public bool IsSuccess { get; set; } = true;
        public string? ErrorMessage { get; set; }
        public long? DurationMs { get; set; }  // How long the action took

        // ─────────────────────────────────────────────
        // TIMESTAMP
        // ─────────────────────────────────────────────
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}