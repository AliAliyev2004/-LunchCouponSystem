

using LunchCouponSystem.Application.DTOs.CouponDTOs;
using LunchCouponSystem.Common.GlobalResponses.Generics;
using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LunchCouponSystem.Infrastructure.Repositories;
public class CouponRepository : ICouponRepository
{
    private readonly AppDbContext _context;

    public CouponRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Coupon?> GetByIdAsync(int id)
    {
        return await _context.Coupons
                             .FirstOrDefaultAsync(c => c.Id == id);
    }



    public async Task AddAsync(Coupon coupon)
    {
        await _context.Coupons.AddAsync(coupon);
    }

    public async Task UpdateAsync(Coupon coupon)
    {
        _context.Coupons.Update(coupon);
    }

    public async Task DeleteAsync(Coupon coupon)
    {
        coupon.IsDeleted = true;
    }

    public async Task<IEnumerable<Coupon>> GetValidCouponsAsync(int companyId, DateTime currentDate)
    {
        return await _context.Coupons
            .Include(c => c.User)
            .Include(c => c.CouponRestaurants)
            .ThenInclude(cr => cr.Restaurant)
            .Where(c => c.CompanyId == companyId &&
                       c.ExpiryDate >= currentDate &&
                       c.IsUsed != true &&
                       c.IsDeleted != true)
            .OrderByDescending(c => c.CreatedDate)
            .ToListAsync();
    }


    public async Task<IEnumerable<Coupon>> GetCouponsByUserAsync(int userId, int companyId)
    {
        return await _context.Coupons
                             .Where(c => c.UserId == userId &&
                                         c.CompanyId == companyId &&
                                         c.IsUsed != true &&
                                         c.IsDeleted != true)
                             .ToListAsync();
    }



    public IQueryable<Coupon> Queryable()
    {
        return _context.Coupons.AsQueryable();
    }


    public async Task AddBulkAsync(IEnumerable<Coupon> coupons)
    {
        await _context.Coupons.AddRangeAsync(coupons);
    }

    public async Task<IEnumerable<Coupon>> GetRedeemedCouponsAsync()
    {
        return await _context.Coupons
            .Where(c => c.IsUsed == true && c.IsDeleted != true)
            .Include(c => c.CouponRestaurants)
            .ToListAsync();
    }
    public async Task<IEnumerable<Coupon>> GetRedeemedCouponsByUserAsync(int userId)
    {
        return await _context.Coupons
            .Where(c => c.UserId == userId && c.IsUsed == true && c.IsDeleted != true)
            .Include(c => c.CouponRestaurants)
            .ToListAsync();
    }



    public async Task<Coupon> GetByCodeAsync(string code)
    {
        return await _context.Coupons
         .Include(c => c.CouponRestaurants)
         .FirstOrDefaultAsync(c => c.Code == code);
    }

    public async Task<IEnumerable<Coupon>> GetAllAsync()
    {
        return await _context.Coupons
            .Include(c => c.User) 
            .Include(c => c.CouponRestaurants) 
            .ToListAsync();
    }

}
