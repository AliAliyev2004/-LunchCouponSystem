using LunchCouponSystem.Domain.Entities;

namespace LunchCouponSystem.Domain.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task SaveRefreshTokenAsync(RefreshToken refreshToken);
    Task<RefreshToken> GetRefreshTokenAsync(string token);
    Task<bool> RevokeRefreshTokenAsync(string token);
}