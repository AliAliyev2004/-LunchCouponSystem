using LunchCouponSystem.Application.DTOs.CompanyDTOs;
using LunchCouponSystem.Common.GlobalResponses.Generics;

namespace LunchCouponSystem.Application.Abstractions.Services;

public interface ICompanyService
{
    Task<ResultPagination<CompanyDto>> GetAllAsync(int pageNumber, int pageSize);
    Task<Result<CompanyDto>> GetByIdAsync(int id);
    Task<Result<CompanyDto>> CreateAsync(CompanyCreateDto dto);
    Task<Result<CompanyDto>> UpdateAsync(CompanyDto dto);
    Task<Result<string>> DeleteAsync(int id);
}