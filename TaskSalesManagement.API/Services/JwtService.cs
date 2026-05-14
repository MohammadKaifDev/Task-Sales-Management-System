// Services/JwtService.cs
// Handles all JWT token creation and validation.
// Uses System.IdentityModel.Tokens.Jwt for token generation.
// Reads configuration from appsettings.json JwtSettings section.

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TaskSalesManagement.API.Interfaces;
using TaskSalesManagement.API.Models;

namespace TaskSalesManagement.API.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        // Read JWT settings from appsettings.json
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _accessTokenExpiryMinutes;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;

            // Read values from appsettings.json → JwtSettings section
            _secretKey = _configuration["JwtSettings:SecretKey"]!;
            _issuer = _configuration["JwtSettings:Issuer"]!;
            _audience = _configuration["JwtSettings:Audience"]!;
            _accessTokenExpiryMinutes = int.Parse(
                _configuration["JwtSettings:AccessTokenExpiryMinutes"]!);
        }

        // ─────────────────────────────────────────────
        // GENERATE ACCESS TOKEN
        // Creates a signed JWT with user identity claims
        // ─────────────────────────────────────────────
        public string GenerateAccessToken(ApplicationUser user, IList<string> roles)
        {
            // Claims are pieces of information embedded in the token
            // The client can read these without calling the server
            var claims = new List<Claim>
            {
                // Standard JWT claims
                new Claim(JwtRegisteredClaimNames.Sub,   user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat,
                    DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),

                // Custom claims for our application
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email,          user.Email!),
                new Claim(ClaimTypes.Name,           user.FullName),
                new Claim("EmployeeId",
                    user.EmployeeId?.ToString() ?? string.Empty)
            };

            // Add all user roles as claims (Admin, User, etc.)
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Create the signing key from our secret
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Build the JWT token descriptor
            var tokenDescriptor = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(_accessTokenExpiryMinutes),
                signingCredentials: credentials
            );

            // Serialize to the JWT string format: header.payload.signature
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        // ─────────────────────────────────────────────
        // GENERATE REFRESH TOKEN
        // A secure random string - stored in the database
        // ─────────────────────────────────────────────
        public string GenerateRefreshToken()
        {
            // 64 random bytes → Base64 string = 88 character token
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        // ─────────────────────────────────────────────
        // GET CLAIMS FROM EXPIRED TOKEN
        // Used in refresh flow - extracts user ID from
        // expired token without validating its lifetime
        // ─────────────────────────────────────────────
        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            // Validation parameters - same as normal but lifetime NOT validated
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = false, // ← KEY: ignore expiry for refresh
                ValidIssuer = _issuer,
                ValidAudience = _audience,
                IssuerSigningKey = new SymmetricSecurityKey(
                                              Encoding.UTF8.GetBytes(_secretKey))
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                // Validate everything EXCEPT lifetime
                var principal = tokenHandler.ValidateToken(
                    token, tokenValidationParameters, out var validatedToken);

                // Extra check: ensure algorithm is what we expect
                if (validatedToken is not JwtSecurityToken jwtToken ||
                    !jwtToken.Header.Alg.Equals(
                        SecurityAlgorithms.HmacSha256,
                        StringComparison.InvariantCultureIgnoreCase))
                {
                    return null;
                }

                return principal;
            }
            catch
            {
                // Return null if token cannot be parsed at all
                return null;
            }
        }
    }
}