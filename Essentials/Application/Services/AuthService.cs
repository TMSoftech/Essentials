using Essentials.Core.DTOs;
using Essentials.Core.Entities;
using Essentials.Core.Interfaces;
using Essentials.Core.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Essentials.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, string ipAddress)
        {
            try
            {
                _logger.LogDebug("Attempting to find user: {UserName}", request.UserName);
                var user = await _unitOfWork.Repository<UserMaster>()
                    .FirstOrDefaultAsync(u => u.username == request.UserName && u.isactive);

                if (user == null)
                {
                    _logger.LogWarning("Login failed: User not found or inactive - {UserName}", request.UserName);
                    return new LoginResponseDto
                    {
                        Success = false,
                        Message = "Invalid username or password"
                    };
                }

                if (user.islocked && user.lockoutend > DateTime.UtcNow)
                {
                    _logger.LogWarning("Login failed: Account locked - {UserName}, LockoutEnd: {LockoutEnd}", request.UserName, user.lockoutend);
                    return new LoginResponseDto
                    {
                        Success = false,
                        Message = $"Account is locked until {user.lockoutend.Value.ToLocalTime():yyyy-MM-dd HH:mm}"
                    };
                }

                if (!VerifyPassword(request.Password, user.passwordhash, user.passwordsalt))
                {
                    user.failedloginattempts++;
                    _logger.LogWarning("Login failed: Invalid password - {UserName}, Failed attempts: {FailedAttempts}", request.UserName, user.failedloginattempts);

                    if (user.failedloginattempts >= 5)
                    {
                        user.islocked = true;
                        user.lockoutend = DateTime.UtcNow.AddMinutes(30);
                        _logger.LogWarning("Account locked due to multiple failed attempts - {UserName}, Lockout until: {LockoutEnd}", request.UserName, user.lockoutend);
                    }

                    try
                    {
                        await _unitOfWork.Repository<UserMaster>().UpdateAsync(user);
                        await _unitOfWork.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error updating failed login attempts for user: {UserName}", request.UserName);
                    }

                    return new LoginResponseDto
                    {
                        Success = false,
                        Message = user.islocked ? $"Account is locked until {user.lockoutend.Value.ToLocalTime():yyyy-MM-dd HH:mm}" : "Invalid username or password"
                    };
                }

                user.failedloginattempts = 0;
                user.islocked = false;
                user.lockoutend = null;
                user.lastlogindate = DateTime.UtcNow;
                await _unitOfWork.Repository<UserMaster>().UpdateAsync(user);

                var auditLog = new AuditLog
                {
                    userid = user.userid,
                    username = user.username,
                    actiontype = "LOGIN",
                    ipaddress = ipAddress,
                    description = "User logged in successfully",
                    actiondate = DateTime.UtcNow
                };
                await _unitOfWork.Repository<AuditLog>().AddAsync(auditLog);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("User logged in successfully: {UserName} from IP: {IpAddress}", request.UserName, ipAddress);

                var userDto = await MapUserToDto(user);
                var token = GenerateJwtToken(userDto);

                return new LoginResponseDto
                {
                    Success = true,
                    Message = "Login successful",
                    Token = token,
                    User = userDto
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login for user: {UserName} from IP: {IpAddress}", request.UserName, ipAddress);
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "An unexpected error occurred. Please try again later."
                };
            }
        }

        public async Task<bool> RegisterUserAsync(RegisterUserDto request, int createdBy)
        {
            var existingUser = await _unitOfWork.Repository<UserMaster>()
                .FirstOrDefaultAsync(u => u.username == request.UserName || u.email == request.Email);

            if (existingUser != null)
                return false;

            var (hash, salt) = HashPassword(request.Password);

            var user = new UserMaster
            {
                username = request.UserName,
                email = request.Email,
                firstname = request.FirstName,
                lastname = request.LastName,
                phonenumber = request.PhoneNumber,
                passwordhash = hash,
                passwordsalt = salt,
                isactive = true,
                createdby = createdBy,
                createddate = DateTime.UtcNow
            };

            await _unitOfWork.Repository<UserMaster>().AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            foreach (var roleId in request.RoleIds)
            {
                var userRole = new UserRoles
                {
                    userid = user.userid,
                    roleid = roleId,
                    isactive = true,
                    createdby = createdBy,
                    createddate = DateTime.UtcNow
                };
                await _unitOfWork.Repository<UserRoles>().AddAsync(userRole);
            }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordDto request)
        {
            var user = await _unitOfWork.Repository<UserMaster>().GetByIdAsync(request.UserId);
            if (user == null)
                return false;

            if (!VerifyPassword(request.OldPassword, user.passwordhash, user.passwordsalt))
                return false;

            var (hash, salt) = HashPassword(request.NewPassword);
            user.passwordhash = hash;
            user.passwordsalt = salt;
            user.modifieddate = DateTime.UtcNow;

            await _unitOfWork.Repository<UserMaster>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<UserDto?> GetUserByIdAsync(int userId)
        {
            var user = await _unitOfWork.Repository<UserMaster>().GetByIdAsync(userId);
            if (user == null)
                return null;

            return await MapUserToDto(user);
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Repository<UserMaster>().GetAllAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                userDtos.Add(await MapUserToDto(user));
            }

            return userDtos;
        }

        public async Task<bool> DeactivateUserAsync(int userId, int modifiedBy)
        {
            var user = await _unitOfWork.Repository<UserMaster>().GetByIdAsync(userId);
            if (user == null)
                return false;

            user.isactive = false;
            user.modifiedby = modifiedBy;
            user.modifieddate = DateTime.UtcNow;

            await _unitOfWork.Repository<UserMaster>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UnlockUserAsync(int userId)
        {
            var user = await _unitOfWork.Repository<UserMaster>().GetByIdAsync(userId);
            if (user == null)
                return false;

            user.islocked = false;
            user.lockoutend = null;
            user.failedloginattempts = 0;

            await _unitOfWork.Repository<UserMaster>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto request)
        {
            var user = await _unitOfWork.Repository<UserMaster>()
                .FirstOrDefaultAsync(u => u.email == request.Email && u.isactive);

            if (user == null)
                return false;

            // In a production environment, you would verify the reset token here
            // For now, we'll skip token verification for simplicity

            var (hash, salt) = HashPassword(request.NewPassword);
            user.passwordhash = hash;
            user.passwordsalt = salt;
            user.modifieddate = DateTime.UtcNow;
            user.failedloginattempts = 0;
            user.islocked = false;
            user.lockoutend = null;

            await _unitOfWork.Repository<UserMaster>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Password reset successfully for user: {Email}", request.Email);
            return true;
        }

        public async Task<bool> AdminResetPasswordAsync(AdminResetPasswordDto request, int modifiedBy)
        {
            var user = await _unitOfWork.Repository<UserMaster>()
                .FirstOrDefaultAsync(u => u.username == request.UserName);

            if (user == null)
            {
                _logger.LogWarning("Admin reset password failed: User not found - {UserName}", request.UserName);
                return false;
            }

            var (hash, salt) = HashPassword(request.NewPassword);
            user.passwordhash = hash;
            user.passwordsalt = salt;
            user.modifiedby = modifiedBy;
            user.modifieddate = DateTime.UtcNow;
            user.failedloginattempts = 0;
            user.islocked = false;
            user.lockoutend = null;

            await _unitOfWork.Repository<UserMaster>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Admin reset password successfully for user: {UserName} by userId: {ModifiedBy}", request.UserName, modifiedBy);
            return true;
        }

        public string GenerateJwtToken(UserDto user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere12345678901234567890"));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("FullName", user.FullName)
            };

            foreach (var role in user.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "CBSManagementSystem",
                audience: _configuration["Jwt:Audience"] ?? "CBSManagementSystem",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<UserDto> MapUserToDto(UserMaster user)
        {
            var userRoles = await _unitOfWork.Repository<UserRoles>()
                .FindAsync(ur => ur.userid == user.userid && ur.isactive);

            var roles = new List<string>();
            foreach (var ur in userRoles)
            {
                var role = await _unitOfWork.Repository<RoleMaster>().GetByIdAsync(ur.roleid);
                if (role != null)
                    roles.Add(role.rolename);
            }

            return new UserDto
            {
                UserId = user.userid,
                UserName = user.username,
                Email = user.email,
                FirstName = user.firstname,
                LastName = user.lastname,
                Roles = roles,
                LastLoginDate = user.lastlogindate
            };
        }

        private (string hash, string salt) HashPassword(string password)
        {
            using var hmac = new HMACSHA512();
            var salt = Convert.ToBase64String(hmac.Key);
            var hash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
            return (hash, salt);
        }

        private bool VerifyPassword(string password, string hash, string salt)
        {
            var saltBytes = Convert.FromBase64String(salt);
            using var hmac = new HMACSHA512(saltBytes);
            var computedHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
            return computedHash == hash;
        }
    }
}
