using CityInfoAPI.Models;

namespace CityInfoAPI.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user, IEnumerable<string> roles);
        string GenerateRefreshToken();
        Task<bool> ValidateRefreshTokenAsync(string token);
        Task<RefreshToken> CreateRefreshTokenAsync(int userId, string jwtId);
        Task RevokeRefreshTokenAsync(string token);
        Task RevokeAllUserTokensAsync(int userId);
        Task CleanupExpiredTokensAsync();
    }
}