using LunchCouponSystem.Application.DTOs.CompanyDTOs;
using LunchCouponSystem.Application.DTOs.RestaurantDTOs;
using LunchCouponSystem.Common.GlobalResponses;
using LunchCouponSystem.Common.GlobalResponses.Generics;
using LunchCouponSystem.Domain.Entities;

namespace LunchCouponSystem.Application.Abstractions.Services;

public interface IRestaurantService
{
    Task<ResultPagination<RestaurantDto>> GetAllRestaurantsByCompanyAsync( int pageNumber, int pageSize);
    Task<Result<RestaurantDto>> CreateAsync(RestaurantCreateDto dto);
    Task<Result<string>> DeleteAsync(int id);
    Task<ResultPagination<RestaurantDto>> GetAllAsync(int pageNumber, int pageSize);
    Task<Result<RestaurantDto>> GetByIdAsync(int id);
    Task<Result<RestaurantDto>> UpdateAsync(RestaurantDto dto);
}
