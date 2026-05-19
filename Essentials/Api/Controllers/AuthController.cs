using Essentials.Core.DTOs;
using Essentials.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Essentials.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
                {
                    _logger.LogWarning("Login attempt with invalid request data");
                    return BadRequest(new { success = false, message = "Username and password are required" });
                }

                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
                _logger.LogInformation("Login attempt for user: {UserName} from IP: {IpAddress}", request.UserName, ipAddress);

                var result = await _authService.LoginAsync(request, ipAddress);

                if (!result.Success)
                {
                    _logger.LogWarning("Failed login attempt for user: {UserName}. Reason: {Message}", request.UserName, result.Message);
                    return Unauthorized(result);
                }

                _logger.LogInformation("Successful login for user: {UserName}", request.UserName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during login for user: {UserName}", request?.UserName ?? "Unknown");
                return StatusCode(500, new { success = false, message = "An error occurred while processing your login request. Please try again later." });
            }
        }

        [HttpPost("register")]
        [Authorize(Roles = "Super Admin,Admin")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                _logger.LogInformation("User registration attempt by userId: {UserId} for new user: {UserName}", userId, request.UserName);

                var result = await _authService.RegisterUserAsync(request, userId);

                if (!result)
                {
                    _logger.LogWarning("Failed to register user: {UserName}. User may already exist", request.UserName);
                    return BadRequest(new { message = "User already exists or registration failed" });
                }

                _logger.LogInformation("Successfully registered user: {UserName}", request.UserName);
                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while registering user: {UserName}", request?.UserName ?? "Unknown");
                return StatusCode(500, new { message = "An error occurred during registration. Please try again later." });
            }
        }

        [HttpPost("setup-admin")]
        [AllowAnonymous]
        public async Task<IActionResult> SetupAdmin([FromBody] RegisterUserDto request)
        {
            try
            {
                _logger.LogInformation("Admin setup attempt for user: {UserName}", request.UserName);

                var users = await _authService.GetAllUsersAsync();
                if (users.Any())
                {
                    _logger.LogWarning("Admin setup attempted but users already exist");
                    return BadRequest(new { message = "Admin user already exists. Please use the login page." });
                }

                var result = await _authService.RegisterUserAsync(request, 0);

                if (!result)
                {
                    _logger.LogError("Failed to create admin user: {UserName}", request.UserName);
                    return BadRequest(new { message = "Failed to create admin user" });
                }

                _logger.LogInformation("Successfully created admin user: {UserName}", request.UserName);
                return Ok(new { message = "Admin user created successfully. You can now login." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during admin setup for user: {UserName}", request?.UserName ?? "Unknown");
                return StatusCode(500, new { message = "An error occurred during admin setup. Please try again later." });
            }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request)
        {
            var result = await _authService.ChangePasswordAsync(request);

            if (!result)
                return BadRequest(new { message = "Password change failed" });

            return Ok(new { message = "Password changed successfully" });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request)
        {
            try
            {
                _logger.LogInformation("Password reset attempt for email: {Email}", request.Email);

                var result = await _authService.ResetPasswordAsync(request);

                if (!result)
                {
                    _logger.LogWarning("Password reset failed for email: {Email}", request.Email);
                    return BadRequest(new { message = "Password reset failed. Please check your email address." });
                }

                _logger.LogInformation("Password reset successful for email: {Email}", request.Email);
                return Ok(new { message = "Password reset successfully. You can now login with your new password." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during password reset for email: {Email}", request.Email);
                return StatusCode(500, new { message = "An error occurred during password reset. Please try again later." });
            }
        }

        [HttpPost("admin-reset-password")]
        [Authorize(Roles = "Super Admin,Admin")]
        public async Task<IActionResult> AdminResetPassword([FromBody] AdminResetPasswordDto request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                _logger.LogInformation("Admin password reset attempt for user: {UserName} by userId: {AdminId}", request.UserName, userId);

                var result = await _authService.AdminResetPasswordAsync(request, userId);

                if (!result)
                {
                    _logger.LogWarning("Admin password reset failed for user: {UserName}", request.UserName);
                    return BadRequest(new { message = "User not found or password reset failed." });
                }

                _logger.LogInformation("Admin password reset successful for user: {UserName}", request.UserName);
                return Ok(new { message = $"Password reset successfully for user {request.UserName}." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during admin password reset for user: {UserName}", request.UserName);
                return StatusCode(500, new { message = "An error occurred during password reset. Please try again later." });
            }
        }

        [HttpGet("users")]
        [Authorize(Roles = "Super Admin,Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _authService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("users/{id}")]
        [Authorize]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _authService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost("users/{id}/deactivate")]
        [Authorize(Roles = "Super Admin,Admin")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var result = await _authService.DeactivateUserAsync(id, userId);

            if (!result)
                return NotFound();

            return Ok(new { message = "User deactivated successfully" });
        }

        [HttpPost("users/{id}/unlock")]
        [Authorize(Roles = "Super Admin,Admin")]
        public async Task<IActionResult> UnlockUser(int id)
        {
            var result = await _authService.UnlockUserAsync(id);

            if (!result)
                return NotFound();

            return Ok(new { message = "User unlocked successfully" });
        }
    }
}
