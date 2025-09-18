using LunchCouponSystem.Common.GlobalResponses.Generics;
using LunchCouponSystem.Domain.Entities;
using System.Linq.Expressions;

namespace LunchCouponSystem.Domain.Interfaces.Repositories;

public interface ICouponRepository
{

    Task<Coupon?> GetByIdAsync(int id);
    Task AddAsync(Coupon coupon);
    Task UpdateAsync(Coupon coupon);
    Task<IEnumerable<Coupon>> GetAllAsync();
    Task<IEnumerable<Coupon>> GetValidCouponsAsync(int companyId, DateTime currentDate);
    Task<IEnumerable<Coupon>> GetCouponsByUserAsync(int userId, int companyId);
    Task<IEnumerable<Coupon>> GetRedeemedCouponsAsync();
    Task<IEnumerable<Coupon>> GetRedeemedCouponsByUserAsync(int userId);
    Task AddBulkAsync(IEnumerable<Coupon> coupons);
    Task<Coupon> GetByCodeAsync(string code);
    IQueryable<Coupon> Queryable();

}