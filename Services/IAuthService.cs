using WMVCS_ST10484249.Models;
using WMVCS_ST10484249.Models.DTOs;

namespace WMVCS_ST10484249.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<LoginResponse> RegisterAsync(RegisterRequest request);
        Task<LoginResponse> RefreshTokenAsync(RefreshTokenRequest request);
        Task<bool> ForgotPasswordAsync(ForgotPasswordRequest request);
        Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
        Task<bool> EnableTwoFactorAsync(string userId);
        Task<bool> DisableTwoFactorAsync(string userId);
        Task<bool> VerifyTwoFactorAsync(string userId, string code);
        Task LogoutAsync(string userId, string refreshToken);
        Task<UserInfo> GetUserInfoAsync(string userId);
        Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    }
}
