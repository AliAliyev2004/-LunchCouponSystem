using LunchCouponSystem.Domain.Entities;
using System.Security.Claims;

namespace LunchCouponSystem.Domain.Interfaces.Services;

public interface IJwtService
{
    string GenerateToken(User user);
    ClaimsPrincipal? ValidateToken(string token);
    public string GenerateRefreshToken();
}