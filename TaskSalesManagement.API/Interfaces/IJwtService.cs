// Interfaces/IJwtService.cs
// Defines the contract for JWT token operations.
// Separated from AuthService so token logic is reusable
// and independently testable.

using System.Security.Claims;
using TaskSalesManagement.API.Models;

namespace TaskSalesManagement.API.Interfaces
{
    public interface IJwtService
    {
        /// <summary>Generate a signed JWT access token for the given user</summary>
        string GenerateAccessToken(ApplicationUser user, IList<string> roles);

        /// <summary>Generate a cryptographically secure refresh token string</summary>
        string GenerateRefreshToken();

        /// <summary>
        /// Extract claims from an expired access token.
        /// Used during token refresh to identify the user
        /// without requiring a new login.
        /// </summary>
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}