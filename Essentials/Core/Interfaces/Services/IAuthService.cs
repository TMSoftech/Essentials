using Essentials.Core.DTOs;

namespace Essentials.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request, string ipAddress);
        Task<bool> RegisterUserAsync(RegisterUserDto request, int createdBy);
        Task<bool> ChangePasswordAsync(ChangePasswordDto request);
        Task<bool> ResetPasswordAsync(ResetPasswordDto request);
        Task<bool> AdminResetPasswordAsync(AdminResetPasswordDto request, int modifiedBy);
        Task<UserDto?> GetUserByIdAsync(int userId);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<bool> DeactivateUserAsync(int userId, int modifiedBy);
        Task<bool> UnlockUserAsync(int userId);
        string GenerateJwtToken(UserDto user);
    }
}
