using LunchCouponSystem.Application.DTOs.CouponDTOs;
using LunchCouponSystem.Common.GlobalResponses;
using LunchCouponSystem.Common.GlobalResponses.Generics;

namespace LunchCouponSystem.Application.Abstractions.Services;

public interface ICouponRedemptionService
{
    Task<ResultPagination<CouponRedemptionDto>> GetAllAsync(int pageNumber, int pageSize);
    Task<Result<CouponRedemptionDto>> GetByIdAsync(int id);
    Task<Result<CouponRedemptionDto>> GetByCouponIdAsync(int id);
    Task<Result<(byte[] FileBytes, string FileName)>> RedeemCouponAsync(string couponCode);
}
