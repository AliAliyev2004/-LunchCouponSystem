using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.CouponDTOs;
using LunchCouponSystem.Application.Security;
using LunchCouponSystem.Common.GlobalResponses.Generics;
using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Interfaces;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text;

namespace LunchCouponSystem.Application.Services;
public class CouponRedemptionService : ICouponRedemptionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserContext _userContext;
  
    private readonly ILogger<CouponRedemptionService> _logger;

    public CouponRedemptionService(IUnitOfWork unitOfWork, IUserContext userContext, ILogger<CouponRedemptionService> logger)
    {
        _unitOfWork = unitOfWork;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task<ResultPagination<CouponRedemptionDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        var userRole = _userContext.MustGetUserRole();
        var userId = _userContext.MustGetUserId();

        var redemptions = await _unitOfWork.CouponRedemptions.GetAllAsync();


        IEnumerable<CouponRedemption> filteredRedemptions = redemptions;

        if (userRole == "Admin")
        {
            var companyId = _userContext.MustGetCompanyId();
            filteredRedemptions = redemptions.Where(r => r.User != null && r.User.CompanyId == companyId);
        }
        else if (userRole == "Employee")
        {
            filteredRedemptions = redemptions.Where(r => r.UserId == userId);
        }
        else if (userRole == "Cashier")
        {
            var cashier = await _unitOfWork.Users.GetByIdAsync(userId);
            if (cashier?.RestaurantId == null)
                return ResultPagination<CouponRedemptionDto>.Failure("Cashier restaurant not found.");

            filteredRedemptions = redemptions.Where(r => r.RestaurantId == cashier.RestaurantId);
        }

        var totalCount = filteredRedemptions.Count();

        var pagedRedemptions = filteredRedemptions
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dto = pagedRedemptions.Adapt<List<CouponRedemptionDto>>();

        return ResultPagination<CouponRedemptionDto>.Success(dto, totalCount, pageNumber, pageSize);
    }



    public async Task<Result<CouponRedemptionDto>> GetByCouponIdAsync(int id)
    {
        var coupon = await _unitOfWork.Coupons.GetByIdAsync(id);
        if (coupon == null)
            return Result<CouponRedemptionDto>.Failure("Coupon not found.");

        if (coupon.IsUsed)
        {
            var redemptions = await _unitOfWork.CouponRedemptions.GetByCouponIdAsync(id);

            var redemption = redemptions.FirstOrDefault();
            if (redemption == null)
                return Result<CouponRedemptionDto>.Failure("Coupon redemption not found.");

            var dto = redemption.Adapt<CouponRedemptionDto>();
            return Result<CouponRedemptionDto>.Success(dto);
        }
        else
        {
            return Result<CouponRedemptionDto>.Failure("Coupon is not used.");
        }
    }



    public async Task<Result<CouponRedemptionDto>> GetByIdAsync(int id)
    {
        var userId = _userContext.MustGetUserId();
        var userRole = _userContext.MustGetUserRole();

        var redemption = await _unitOfWork.CouponRedemptions.GetByIdAsync(id);
        if (redemption == null)
            return Result<CouponRedemptionDto>.Failure("Redemption  not found.");


        if (userRole == "Admin" && redemption.User?.CompanyId != _userContext.MustGetCompanyId())
            return Result<CouponRedemptionDto>.Failure("You are not authorized to access this redemption.");

        if (userRole == "Employee" && redemption.UserId != userId)
            return Result<CouponRedemptionDto>.Failure("You can only access your own redemption records.");

        if (userRole == "Cashier")
        {
            var cashier = await _unitOfWork.Users.GetByIdAsync(userId);
            if (cashier?.RestaurantId == null)
                return Result<CouponRedemptionDto>.Failure("Restaurant not assigned.");

            if (redemption.RestaurantId != cashier.RestaurantId)
                return Result<CouponRedemptionDto>.Failure("You are not authorized to access this redemption for this restaurant.");
        }

        var dto = redemption.Adapt<CouponRedemptionDto>();
        return Result<CouponRedemptionDto>.Success(dto);
    }





    public async Task<Result<(byte[] FileBytes, string FileName)>> RedeemCouponAsync(string couponCode)
    {
        var couponRepo = _unitOfWork.Coupons;
        var redemptionRepo = _unitOfWork.CouponRedemptions;

        if (!_userContext.UserId.HasValue)
            return Result<(byte[], string)>.Failure("Cashier ID is missing.");

        int cashierId = _userContext.UserId.Value;
        User cashier = await _unitOfWork.Users.GetByIdAsync(cashierId);

        if (cashier?.RestaurantId == null)
            return Result<(byte[], string)>.Failure("Cashier's restaurant not found.");

        var coupon = await couponRepo.GetByCodeAsync(couponCode);
        if (coupon == null)
            return Result<(byte[], string)>.Failure("Coupon not found.");

        if (coupon.IsUsed)
            return Result<(byte[], string)>.Failure("Coupon has already been used.");

        if (coupon.ExpiryDate < DateTime.Now)
            return Result<(byte[], string)>.Failure("Coupon has expired.");
        var validRestaurantIds = coupon.CouponRestaurants.Select(cr => cr.RestaurantId).ToList();

        if (!validRestaurantIds.Contains(cashier.RestaurantId.Value))
            return Result<(byte[], string)>.Failure("This coupon is not valid for this restaurant.");

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var redemption = new CouponRedemption
            {
                CouponId = coupon.Id,
                CashierId = cashierId,
                RestaurantId = cashier.RestaurantId.Value,
                RedeemedAt = DateTime.Now,
                UserId = coupon.UserId
            };

            await redemptionRepo.AddAsync(redemption);
            coupon.IsUsed = true;
            await couponRepo.UpdateAsync(coupon);
            await _unitOfWork.CommitAsync();

            var encryptedContent = Convert.ToBase64String(Encoding.UTF8.GetBytes(coupon.Code));
            var fileName = GenerateFileName("Company", coupon.UserId);
            var fileBytes = Encoding.UTF8.GetBytes(encryptedContent);

            return Result<(byte[], string)>.Success((fileBytes, fileName));
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "An error occurred during coupon redemption.");
            return Result<(byte[], string)>.Failure("An error occurred.");
        }
    }


    private string GenerateFileName(string company, int userId)
    {
        var safeCompany = string.IsNullOrEmpty(company)
            ? "NoCompany"
            : string.Join("_", company.Split(Path.GetInvalidFileNameChars()));

        return $"{safeCompany}_{userId}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.txt";
    }




}