using LunchCouponSystem.Application.DTOs.CouponDTOs;
using LunchCouponSystem.Common.GlobalResponses;
using LunchCouponSystem.Common.GlobalResponses.Generics;

namespace LunchCouponSystem.Application.Abstractions.Services;

public interface ICouponService
{
    Task<Result> AddBulkAsync(CouponCreateDto dto);
    Task<Result> DeleteAsync(int id);
    Task<ResultPagination<CouponDto>> GetAllByCompanyAsync(int companyId, int pageNumber, int pageSize);
    Task<Result<CouponDto>> GetByIdAsync(int id);
    Task<ResultPagination<CouponDto>> GetCouponsByUserAsync(int userId, int pageNumber, int pageSize);
    Task<Result<IEnumerable<CouponDto>>> GetValidCouponsAsync(int companyId, DateTime currentDate);
    Task<ResultPagination<CouponDto>> GetRedeemedCouponsAsync(int pageNumber, int pageSize);

}
