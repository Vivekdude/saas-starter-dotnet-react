using SaaSStarterKit.Core.Entities;

namespace SaaSStarterKit.Core.Interfaces;

public interface IAuthService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    Task<(string AccessToken, string RefreshToken)> RefreshTokensAsync(string refreshToken);
    Task RevokeRefreshTokenAsync(Guid userId);
}
