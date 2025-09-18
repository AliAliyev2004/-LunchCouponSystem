using LunchCouponSystem.Domain.Interfaces.Repositories;

namespace LunchCouponSystem.Domain.Interfaces;

using Microsoft.EntityFrameworkCore.Storage;
using System.Threading.Tasks;

public interface IUnitOfWork 
{
    IUserRepository Users { get; }
    ICouponRepository Coupons { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    IRestaurantRepository Restaurants { get; }
    ICompanyRepository Companies { get; }
    ICouponRedemptionRepository CouponRedemptions { get; }

    Task<IDbContextTransaction> BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
    Task<int> SaveChangesAsync();
}