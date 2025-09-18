using FluentValidation;
using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.CouponDTOs;
using LunchCouponSystem.Application.DTOs.RestaurantDTOs;
using LunchCouponSystem.Application.Security;
using LunchCouponSystem.Common.GlobalResponses;
using LunchCouponSystem.Common.GlobalResponses.Generics;
using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Interfaces;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace LunchCouponSystem.Application.Services;
public class CouponService : ICouponService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CouponCreateDto> _couponCreateValidator;
    private readonly IUserContext _userContext;

    public CouponService(
        IUnitOfWork unitOfWork,
        IValidator<CouponCreateDto> couponCreateValidator,
        IUserContext userContext)
    {
        _unitOfWork = unitOfWork;
        _couponCreateValidator = couponCreateValidator;
        _userContext = userContext;
    }

    public async Task<Result> AddBulkAsync(CouponCreateDto dto)
    {
        try
        {
            var validationResult = await _couponCreateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return Result.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToArray(), 400);
            }

            var adminId = _userContext.MustGetUserId();
            var coupons = new List<Coupon>();

            if (dto.RestaurantId == null || !dto.RestaurantId.Any())
            {
                return Result.Failure("Restaurant IDs are required.", 400);
            }
            if (dto.EmployeeId == null || !dto.EmployeeId.Any())
            {
                return Result.Failure("Employee IDs are required.", 400);
            }

            foreach (var employeeId in dto.EmployeeId)
            {
                var employee = await _unitOfWork.Users.GetByIdAsync(employeeId);
                if (employee == null || employee.IsDeleted == true)
                {
                    return Result.Failure($"Employee with ID {employeeId} does not exist or is deleted.", 404);
                }

                var companyId = employee.CompanyId;

                for (int i = 0; i < dto.NumberOfCoupons; i++)
                {
                    var coupon = new Coupon
                    {
                        Code = Guid.NewGuid().ToString("N")[..10],
                        ExpiryDate = dto.ExpiryDate,
                        IssuedAt = DateTime.UtcNow,
                        StartDate=dto.StartDate,
                        IsUsed = false,
                        UserId = employeeId,
                        CompanyId = employee.CompanyId ??0,
                        CreatedBy = adminId,
                        CreatedDate = DateTime.UtcNow,
                        CouponRestaurants = dto.RestaurantId.Select(rId => new CouponRestaurant
                        {
                            RestaurantId = rId
                        }).ToList()
                    };

                    coupons.Add(coupon);
                }
            }
            await _unitOfWork.Coupons.AddBulkAsync(coupons);
            await _unitOfWork.CommitAsync();

            return Result.Success(201);
        }
        catch (Exception ex)
        {
            var fullMessage = $"Error: {ex.Message} | Inner: {ex.InnerException?.Message}";
            Console.WriteLine(fullMessage);

            return Result.Failure(fullMessage, 500);
        }
    }
    public async Task<Result> DeleteAsync(int id)
    {
        try
        {
            var coupon = await _unitOfWork.Coupons.GetByIdAsync(id);
            if (coupon == null)
                return Result.Failure("Coupon not found", 404);


            coupon.IsDeleted = true;
            await _unitOfWork.Coupons.UpdateAsync(coupon);
            await _unitOfWork.CommitAsync();

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message, 500);
        }
    }

    public async Task<ResultPagination<CouponDto>> GetAllByCompanyAsync(int companyId, int pageNumber, int pageSize)
    {
        try
        {
            var query = _unitOfWork.Coupons.Queryable()
                .Include(c=>c.User)
                .Include(c => c.CouponRestaurants)  
                    .ThenInclude(cr=>cr.Restaurant)
                .Where(c => c.CompanyId == companyId && c.IsDeleted != true);

            var totalCount = await query.CountAsync();

            var pagedCoupons = await query
                .OrderByDescending(c => c.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var couponDtos = pagedCoupons.Select(c => new CouponDto
            {
                Id = c.Id,
                Code = c.Code,
                ExpiryDate = c.ExpiryDate,
                CreateDate=c.CreatedDate,
                CompanyId = c.CompanyId,
                IsUsed = c.IsUsed,
                UserId = c.UserId,
                UserName=c.User.UserName,
                Restaurants = c.CouponRestaurants.Select(cr => new RestaurantDto
                {
                    Id = cr.Restaurant.Id,
                    Name = cr.Restaurant.Name,
                    Location = cr.Restaurant.Location
                }).ToList()
            }).ToList();

            return ResultPagination<CouponDto>.Success(
                couponDtos,
                totalCount,
                pageNumber,
                pageSize
            );
        }
        catch (Exception ex)
        {
            return ResultPagination<CouponDto>.Failure(ex.Message, 500);
        }
    }
    public async Task<Result<CouponDto>> GetByIdAsync(int id)
    {
        try
        {
            var coupon = await _unitOfWork.Coupons.Queryable()
                .Include(c => c.User)
                .Include(c => c.CouponRestaurants) 
                    .ThenInclude(cr=>cr.Restaurant)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (coupon == null)
                return Result<CouponDto>.Failure("Coupon not found", 404);

            var couponDto = coupon.Adapt<CouponDto>();

            couponDto.Restaurants = coupon.CouponRestaurants.Select(cr => new RestaurantDto { 
                Id=cr.Restaurant.Id,
                Name=cr.Restaurant.Name,
                Location=cr.Restaurant.Location
            }).ToList();

            return Result<CouponDto>.Success(couponDto);
        }
        catch (Exception ex)
        {
            return Result<CouponDto>.Failure(ex.Message, 500);
        }
    }

    public async Task<ResultPagination<CouponDto>> GetCouponsByUserAsync(int userId, int pageNumber, int pageSize)
    {
        try
        {
            var query = _unitOfWork.Coupons
                .Queryable()
                .Include(c=>c.User)
                .Include(c => c.CouponRestaurants)
                    .ThenInclude(cr=>cr.Restaurant)
                .Where(c => c.UserId == userId && c.IsDeleted != true);

            var totalCount = await query.CountAsync();

            var coupons = await query
                .OrderByDescending(c => c.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var couponDtos = coupons.Select(c => new CouponDto
            {
                Id = c.Id,
                Code = c.Code,
                IsUsed = c.IsUsed,
                ExpiryDate = c.ExpiryDate,
                CreateDate = c.CreatedDate,
                CompanyId = c.CompanyId,
                UserId = c.UserId,
                UserName=c.User.UserName,
                Restaurants = c.CouponRestaurants.Select(cr => new RestaurantDto {
                    Id=cr.Restaurant.Id,
                    Name=cr.Restaurant.Name,
                    Location=cr.Restaurant.Location}).ToList()
            }).ToList();

            return ResultPagination<CouponDto>.Success(couponDtos, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            return ResultPagination<CouponDto>.Failure($"Error: {ex.Message}", 500);
        }
    }
    public async Task<ResultPagination<CouponDto>> GetRedeemedCouponsAsync(int pageNumber, int pageSize)
    {
        try
        {
            var userId = _userContext.MustGetUserId();
            var userRole = _userContext.MustGetUserRole();

            IEnumerable<Coupon> coupons;

            if (userRole == "Admin")
            {
                var companyId = _userContext.MustGetCompanyId();
                var allCoupons = await _unitOfWork.Coupons.GetAllAsync();
                coupons = allCoupons.Where(c => c.User.CompanyId == companyId && c.IsUsed);
            }
            else if (userRole == "Employee")
            {
                var allCoupons = await _unitOfWork.Coupons.GetAllAsync();
                coupons = allCoupons.Where(c => c.UserId == userId && c.IsUsed);
            }
            else if (userRole == "Cashier")
            {
                var cashier = await _unitOfWork.Users.GetByIdAsync(userId);
                if (cashier?.RestaurantId == null)
                    return ResultPagination<CouponDto>.Failure("Cashier restaurant not found.", 400);

                var restaurantId = cashier.RestaurantId.Value;
                var allCoupons = await _unitOfWork.Coupons.GetAllAsync();

                coupons = allCoupons
                    .Where(c =>
                        c.IsUsed &&
                        c.CouponRestaurants.Any(cr => cr.RestaurantId == restaurantId));
            }
            else
            {
                return ResultPagination<CouponDto>.Failure("Invalid role", 403);
            }

            var totalCount = coupons.Count();

            var pagedCoupons = coupons
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var dtoList = pagedCoupons.Adapt<List<CouponDto>>();

            return ResultPagination<CouponDto>.Success(dtoList, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            return ResultPagination<CouponDto>.Failure($"Error: {ex.Message}", 500);
        }
    }


    public async Task<Result<IEnumerable<CouponDto>>> GetValidCouponsAsync(int companyId, DateTime currentDate)
    {
        try
        {
            var coupons = await _unitOfWork.Coupons.GetValidCouponsAsync(companyId, currentDate);
            if (coupons == null || !coupons.Any())
                return Result<IEnumerable<CouponDto>>.Failure("No valid coupons found", 404);

            var couponDtos = coupons.Select(c => new CouponDto
            {
                Id = c.Id,
                Code = c.Code,
                ExpiryDate = c.ExpiryDate,
                CreateDate = c.CreatedDate,
                IsUsed = c.IsUsed,
                CompanyId = c.CompanyId,
                UserId = c.UserId,
                UserName=c.User.UserName,
                Restaurants = c.CouponRestaurants.Select(cr => new RestaurantDto
                {
                    Id = cr.Restaurant.Id,
                    Name = cr.Restaurant.Name,
                    Location = cr.Restaurant.Location
                }).ToList()
            }).ToList();

            return Result<IEnumerable<CouponDto>>.Success(couponDtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CouponDto>>.Failure(ex.Message, 500);
        }
    }


}
