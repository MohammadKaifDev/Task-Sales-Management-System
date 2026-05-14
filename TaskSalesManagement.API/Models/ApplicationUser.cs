// Models/ApplicationUser.cs
// ApplicationUser extends ASP.NET Core IdentityUser.
// IdentityUser already provides: Id, UserName, Email,
// PasswordHash, PhoneNumber, and security fields.
// We extend it with our own business-specific fields.

using Microsoft.AspNetCore.Identity;

namespace TaskSalesManagement.API.Models
{
    public class ApplicationUser : IdentityUser
    {
        // ─────────────────────────────────────────────
        // EXTENDED PROFILE FIELDS
        // These are added on top of IdentityUser's defaults
        // ─────────────────────────────────────────────

        // User's display name (different from UserName which is for login)
        public string FullName { get; set; } = string.Empty;

        // Links this auth user to an Employee record (optional)
        // Null if the user is a standalone admin account
        public int? EmployeeId { get; set; }

        // Navigation to Employee (if linked)
        public virtual Employee? Employee { get; set; }

        // User role for display: "Admin" or "User"
        public string Role { get; set; } = "User";

        // ─────────────────────────────────────────────
        // REFRESH TOKEN FIELDS
        // Stored in DB to validate refresh requests
        // ─────────────────────────────────────────────

        // The current active refresh token string
        public string? RefreshToken { get; set; }

        // When this refresh token expires
        public DateTime? RefreshTokenExpiry { get; set; }

        // ─────────────────────────────────────────────
        // AUDIT FIELDS
        // ─────────────────────────────────────────────

        // When this account was created
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Last time this user logged in
        public DateTime? LastLoginDate { get; set; }

        // Is this account active? (soft disable without deleting)
        public bool IsActive { get; set; } = true;
    }
}