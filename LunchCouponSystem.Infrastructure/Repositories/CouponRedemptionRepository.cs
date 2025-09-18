using LunchCouponSystem.Application.Security;
using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LunchCouponSystem.Infrastructure.Repositories;

public class CouponRedemptionRepository : ICouponRedemptionRepository
{
    private readonly AppDbContext _context;
    private readonly IUserContext _userContext;

    public CouponRedemptionRepository(AppDbContext context, IUserContext userContext)
    {
        _context = context;
        _userContext = userContext;
    }

    public async Task AddAsync(CouponRedemption couponRedemption)
    {
        couponRedemption.CreatedDate = DateTime.Now;
        couponRedemption.CreatedBy = _userContext.MustGetUserId();
        await _context.CouponRedemptions.AddAsync(couponRedemption);
        await _context.SaveChangesAsync();
    }

    public async Task<List<CouponRedemption>> GetAllAsync()
    {
        return await _context.CouponRedemptions
             .Where(r => r.IsDeleted != true)
             .ToListAsync();
    }

    public async Task<CouponRedemption?> GetByIdAsync(int id)
    {
        return await _context.CouponRedemptions
            .Where(x => x.Id == id &&  x.IsDeleted != true)
            .FirstOrDefaultAsync();
    }

    public async Task<List<CouponRedemption>> GetByUserIdAsync(int userId)
    {
        return await _context.CouponRedemptions
            .Where(r => r.CashierId == userId && r.IsDeleted != true)
            .ToListAsync();
    }

    public async Task<List<CouponRedemption>> GetByCompanyIdAsync(int companyId)
    {
        return await _context.CouponRedemptions
            .Include(r => r.Coupon)
            .ThenInclude(c => c.User)
            .Where(r => r.Coupon.User.CompanyId == companyId && r.IsDeleted !=true)
            .ToListAsync();
    }


    public async Task DeleteAsync(int id)
    {
        var redemption = await _context.CouponRedemptions.FindAsync(id);
        if (redemption == null)
        {
            throw new KeyNotFoundException("Not Found");
        }

        redemption.IsDeleted = true;
        redemption.DeletedDate = DateTime.Now;
        redemption.DeletedBy = _userContext.MustGetUserId();

        _context.CouponRedemptions.Update(redemption);
        await _context.SaveChangesAsync();
    }

    public async Task<List<CouponRedemption>> GetByCouponIdAsync(int couponId)
    {
        return await _context.CouponRedemptions
                             .Where(cr => cr.CouponId == couponId)
                             .ToListAsync();
    }
}





