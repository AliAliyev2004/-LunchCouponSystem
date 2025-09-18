using LunchCouponSystem.Domain.Entities;

namespace LunchCouponSystem.Domain.Interfaces.Repositories;

public interface ICouponRedemptionRepository
{
    Task<CouponRedemption?> GetByIdAsync(int id);
    Task<List<CouponRedemption>> GetAllAsync();
    Task AddAsync(CouponRedemption couponRedemption);
    Task<List<CouponRedemption>> GetByUserIdAsync(int userId);
    Task<List<CouponRedemption>> GetByCompanyIdAsync(int companyId);
    Task DeleteAsync(int id);
    Task<List<CouponRedemption>> GetByCouponIdAsync(int couponId);
}
