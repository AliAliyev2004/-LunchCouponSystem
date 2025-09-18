using LunchCouponSystem.Application.DTOs.Auth;
using LunchCouponSystem.Application.DTOs.EmployeeDTOs;
using LunchCouponSystem.Common.GlobalResponses;

namespace LunchCouponSystem.Application.Abstractions.Services;

public interface IUserService
{
    Task<List<UserDto>> GetEmployeesByCompanyIdAsync();
    Task<List<UserDto>> GetUsersAndCashiersAsync();
    Task<Result> CreateUserAsync(CreateUserDto registerDto);
    Task<Result> UpdateUserAsync(UpdateUserRequest request);
}

