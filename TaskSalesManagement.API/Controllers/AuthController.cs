// Controllers/AuthController.cs
// Handles all authentication HTTP endpoints.
// Register, Login, Refresh, Logout, and Profile.
// These endpoints are publicly accessible (no [Authorize]).
// Everything else in the system requires a valid JWT.

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskSalesManagement.API.Common;
using TaskSalesManagement.API.DTOs.Auth;
using TaskSalesManagement.API.Interfaces;

namespace TaskSalesManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Route: api/auth
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // ─────────────────────────────────────────────────────────
        // POST: api/auth/register
        // Creates a new user account
        // Public endpoint - no [Authorize] needed
        // ─────────────────────────────────────────────────────────
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 400)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 409)]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(
            [FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<AuthResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            var (success, message, data) = await _authService.RegisterAsync(registerDto);

            if (!success)
            {
                // 409 Conflict if email already taken, 400 for other failures
                var statusCode = message.Contains("already registered") ? 409 : 400;
                return StatusCode(statusCode,
                    ApiResponse<AuthResponseDto>.FailureResponse(message, statusCode));
            }

            return CreatedAtAction(nameof(GetProfile), null,
                ApiResponse<AuthResponseDto>.SuccessResponse(data!, message, 201));
        }

        // ─────────────────────────────────────────────────────────
        // POST: api/auth/login
        // Authenticates user and returns JWT tokens
        // Public endpoint - no [Authorize] needed
        // ─────────────────────────────────────────────────────────
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 400)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 401)]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
            [FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<AuthResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            var (success, message, data) = await _authService.LoginAsync(loginDto);

            if (!success)
                return Unauthorized(ApiResponse<AuthResponseDto>.FailureResponse(
                    message, 401));

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(data!, message));
        }

        // ─────────────────────────────────────────────────────────
        // POST: api/auth/refresh-token
        // Issues new token pair using a valid refresh token
        // Public endpoint - called when access token expires
        // ─────────────────────────────────────────────────────────
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), 401)]
        public async Task<ActionResult<ApiResponse<AuthResponseDto>>> RefreshToken(
            [FromBody] RefreshTokenDto refreshTokenDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<AuthResponseDto>.FailureResponse(
                    "Validation failed.", 400, errors));
            }

            var (success, message, data) = await _authService.RefreshTokenAsync(refreshTokenDto);

            if (!success)
                return Unauthorized(ApiResponse<AuthResponseDto>.FailureResponse(
                    message, 401));

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(
                data!, "Token refreshed successfully."));
        }

        // ─────────────────────────────────────────────────────────
        // POST: api/auth/logout
        // Invalidates the user's refresh token
        // Requires authentication - user must be logged in to logout
        // ─────────────────────────────────────────────────────────
        [HttpPost("logout")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 401)]
        public async Task<ActionResult<ApiResponse>> Logout()
        {
            // Extract user ID from the JWT claims
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse.FailureResponse(
                    "Invalid token claims.", 401));

            var (success, message) = await _authService.LogoutAsync(userId);

            if (!success)
                return BadRequest(ApiResponse.FailureResponse(message, 400));

            return Ok(ApiResponse.SuccessNoData(message));
        }

        // ─────────────────────────────────────────────────────────
        // GET: api/auth/me
        // Returns the profile of the currently logged-in user
        // Requires authentication
        // ─────────────────────────────────────────────────────────
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<UserProfileDto>), 401)]
        public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetProfile()
        {
            // ClaimTypes.NameIdentifier is the user ID embedded in the JWT
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiResponse<UserProfileDto>.FailureResponse(
                    "Invalid token.", 401));

            var profile = await _authService.GetUserProfileAsync(userId);

            if (profile is null)
                return NotFound(ApiResponse<UserProfileDto>.FailureResponse(
                    "User profile not found.", 404));

            return Ok(ApiResponse<UserProfileDto>.SuccessResponse(
                profile, "Profile retrieved successfully."));
        }
    }
}