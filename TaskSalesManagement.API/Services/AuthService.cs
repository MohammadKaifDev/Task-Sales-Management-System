// Services/AuthService.cs
// Updated in Phase 5: Added MongoDB activity logging.
// Every auth event now creates a document in MongoDB ActivityLogs.

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskSalesManagement.API.Data;
using TaskSalesManagement.API.DTOs.Auth;
using TaskSalesManagement.API.Interfaces;
using TaskSalesManagement.API.Models;
using TaskSalesManagement.API.MongoDB.Interfaces;

namespace TaskSalesManagement.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private readonly IActivityLogService _activityLog; // ← Phase 5

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtService jwtService,
            IConfiguration configuration,
            AppDbContext context,
            IActivityLogService activityLog)  // ← Phase 5
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
            _configuration = configuration;
            _context = context;
            _activityLog = activityLog;                // ← Phase 5
        }

        // ─────────────────────────────────────────────
        // REGISTER
        // ─────────────────────────────────────────────
        public async Task<(bool Success, string Message, AuthResponseDto? Data)>
            RegisterAsync(RegisterDto dto)
        {
            // Check email uniqueness
            if (await EmailExistsAsync(dto.Email))
            {
                await _activityLog.LogAuthActionAsync(
                    action: "UserRegistrationFailed",
                    userId: null,
                    userName: dto.Email,
                    role: dto.Role,
                    isSuccess: false,
                    description: $"Registration failed - email already exists: {dto.Email}",
                    errorMessage: "Email already registered");

                return (false, $"Email '{dto.Email}' is already registered.", null);
            }

            // Check EmployeeId if provided
            if (dto.EmployeeId.HasValue)
            {
                var exists = await _context.Employees
                    .AnyAsync(e => e.EmployeeId == dto.EmployeeId.Value);

                if (!exists)
                {
                    await _activityLog.LogAuthActionAsync(
                        action: "UserRegistrationFailed",
                        userId: null,
                        userName: dto.Email,
                        role: dto.Role,
                        isSuccess: false,
                        description: $"Registration failed - EmployeeId {dto.EmployeeId} not found",
                        errorMessage: $"Employee ID {dto.EmployeeId} does not exist");

                    return (false,
                        $"Employee with ID {dto.EmployeeId} was not found.", null);
                }
            }

            // Create user
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
                Role = dto.Role,
                EmployeeId = dto.EmployeeId,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, dto.Password);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(", ",
                    createResult.Errors.Select(e => e.Description));

                await _activityLog.LogAuthActionAsync(
                    action: "UserRegistrationFailed",
                    userId: null,
                    userName: dto.Email,
                    role: dto.Role,
                    isSuccess: false,
                    description: $"Identity CreateAsync failed for {dto.Email}",
                    errorMessage: errors);

                return (false, $"Registration failed: {errors}", null);
            }

            // Assign role
            var roleResult = await _userManager.AddToRoleAsync(user, dto.Role);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return (false, "Failed to assign role. Registration rolled back.", null);
            }

            // Generate tokens
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtService.GenerateAccessToken(user, roles);
            var refresh = _jwtService.GenerateRefreshToken();
            var refreshDays = int.Parse(_configuration["JwtSettings:RefreshTokenExpiryDays"]!);
            var expiryMins = int.Parse(_configuration["JwtSettings:AccessTokenExpiryMinutes"]!);

            user.RefreshToken = refresh;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(refreshDays);
            await _userManager.UpdateAsync(user);

            // ✅ Log successful registration
            await _activityLog.LogAuthActionAsync(
                action: "UserRegistered",
                userId: user.Id,
                userName: user.FullName,
                role: dto.Role,
                isSuccess: true,
                description: $"New {dto.Role} account registered: {dto.Email}" +
                             (dto.EmployeeId.HasValue
                                 ? $" (EmployeeId: {dto.EmployeeId})"
                                 : " (Standalone)"));

            return (true, "Registration successful.", new AuthResponseDto
            {
                AccessToken = accessToken,
                TokenType = "Bearer",
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(expiryMins),
                RefreshToken = refresh,
                RefreshTokenExpiry = user.RefreshTokenExpiry,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Role = dto.Role,
                EmployeeId = user.EmployeeId
            });
        }

        // ─────────────────────────────────────────────
        // LOGIN
        // ─────────────────────────────────────────────
        public async Task<(bool Success, string Message, AuthResponseDto? Data)>
            LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null)
            {
                await _activityLog.LogAuthActionAsync(
                    action: "LoginFailed",
                    userId: null,
                    userName: dto.Email,
                    role: null,
                    isSuccess: false,
                    description: $"Login failed - email not found: {dto.Email}",
                    errorMessage: "Invalid email or password");

                return (false, "Invalid email or password.", null);
            }

            if (!user.IsActive)
            {
                await _activityLog.LogAuthActionAsync(
                    action: "LoginFailed",
                    userId: user.Id,
                    userName: user.FullName,
                    role: user.Role,
                    isSuccess: false,
                    description: $"Login failed - account deactivated: {dto.Email}",
                    errorMessage: "Account deactivated");

                return (false,
                    "Your account has been deactivated. Contact an administrator.", null);
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!passwordValid)
            {
                await _activityLog.LogAuthActionAsync(
                    action: "LoginFailed",
                    userId: user.Id,
                    userName: user.FullName,
                    role: user.Role,
                    isSuccess: false,
                    description: $"Login failed - wrong password: {dto.Email}",
                    errorMessage: "Invalid password");

                return (false, "Invalid email or password.", null);
            }

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtService.GenerateAccessToken(user, roles);
            var expiryMins = int.Parse(_configuration["JwtSettings:AccessTokenExpiryMinutes"]!);

            string? refreshToken = null;
            DateTime? refreshExpiry = null;

            if (dto.RememberMe)
            {
                var days = int.Parse(_configuration["JwtSettings:RefreshTokenExpiryDays"]!);
                refreshToken = _jwtService.GenerateRefreshToken();
                refreshExpiry = DateTime.UtcNow.AddDays(days);

                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiry = refreshExpiry;
            }

            user.LastLoginDate = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            // ✅ Log successful login
            await _activityLog.LogAuthActionAsync(
                action: "UserLoggedIn",
                userId: user.Id,
                userName: user.FullName,
                role: roles.FirstOrDefault(),
                isSuccess: true,
                description: $"User logged in: {user.Email}" +
                             (dto.RememberMe ? " (RememberMe on)" : ""));

            return (true, "Login successful.", new AuthResponseDto
            {
                AccessToken = accessToken,
                TokenType = "Bearer",
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(expiryMins),
                RefreshToken = refreshToken,
                RefreshTokenExpiry = refreshExpiry,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Role = roles.FirstOrDefault() ?? "User",
                EmployeeId = user.EmployeeId
            });
        }

        // ─────────────────────────────────────────────
        // LOGOUT
        // ─────────────────────────────────────────────
        public async Task<(bool Success, string Message)> LogoutAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return (false, "User not found.");

            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _userManager.UpdateAsync(user);

            // ✅ Log logout
            await _activityLog.LogAuthActionAsync(
                action: "UserLoggedOut",
                userId: user.Id,
                userName: user.FullName,
                role: user.Role,
                isSuccess: true,
                description: $"User logged out: {user.Email}");

            return (true, "Logged out successfully.");
        }

        // ─────────────────────────────────────────────
        // REFRESH TOKEN
        // ─────────────────────────────────────────────
        public async Task<(bool Success, string Message, AuthResponseDto? Data)>
            RefreshTokenAsync(RefreshTokenDto dto)
        {
            var principal = _jwtService.GetPrincipalFromExpiredToken(dto.AccessToken);
            if (principal is null)
                return (false, "Invalid access token.", null);

            var userId = principal.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return (false, "Invalid token claims.", null);

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null || !user.IsActive)
                return (false, "User not found or deactivated.", null);

            if (user.RefreshToken != dto.RefreshToken)
                return (false, "Invalid refresh token.", null);

            if (user.RefreshTokenExpiry <= DateTime.UtcNow)
                return (false, "Refresh token expired. Please log in again.", null);

            var roles = await _userManager.GetRolesAsync(user);
            var newAccess = _jwtService.GenerateAccessToken(user, roles);
            var newRefresh = _jwtService.GenerateRefreshToken();
            var days = int.Parse(_configuration["JwtSettings:RefreshTokenExpiryDays"]!);
            var expiryMins = int.Parse(_configuration["JwtSettings:AccessTokenExpiryMinutes"]!);

            user.RefreshToken = newRefresh;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(days);
            await _userManager.UpdateAsync(user);

            return (true, "Token refreshed.", new AuthResponseDto
            {
                AccessToken = newAccess,
                TokenType = "Bearer",
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(expiryMins),
                RefreshToken = newRefresh,
                RefreshTokenExpiry = user.RefreshTokenExpiry,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Role = roles.FirstOrDefault() ?? "User",
                EmployeeId = user.EmployeeId
            });
        }

        // ─────────────────────────────────────────────
        // GET PROFILE
        // ─────────────────────────────────────────────
        public async Task<UserProfileDto?> GetUserProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserProfileDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Role = roles.FirstOrDefault() ?? "User",
                EmployeeId = user.EmployeeId,
                CreatedDate = user.CreatedDate,
                LastLoginDate = user.LastLoginDate,
                IsActive = user.IsActive
            };
        }

        // ─────────────────────────────────────────────
        // EMAIL EXISTS CHECK
        // ─────────────────────────────────────────────
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email) is not null;
        }
    }
}