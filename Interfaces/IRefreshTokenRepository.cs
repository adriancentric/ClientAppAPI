using ClientAppAPI.Models;

namespace ClientAppAPI.Interfaces
{
    public interface IRefreshTokenRepository
    {
        RefreshToken? GetByHash(string hash);
        RefreshToken Create(RefreshToken refreshToken);
        bool DeleteByUserId(int userId);
    }
}
