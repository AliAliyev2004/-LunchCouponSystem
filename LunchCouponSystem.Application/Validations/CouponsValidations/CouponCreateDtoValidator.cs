using FluentValidation;
using LunchCouponSystem.Application.DTOs.CouponDTOs;

namespace LunchCouponSystem.Application.Validations.CouponsValidations;
public class CouponCreateDtoValidator : AbstractValidator<CouponCreateDto>
{
    public CouponCreateDtoValidator()
    {
       
        RuleFor(x => x.ExpiryDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("Expiry date must be after the start date.");

        RuleFor(x => x.RestaurantId)
            .NotEmpty().WithMessage("Restaurant IDs are required.")
            .Must(x => x != null && x.Any()).WithMessage("At least one restaurant ID must be provided.");

        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("Employee IDs are required.")
            .Must(x => x != null && x.Any()).WithMessage("At least one employee ID must be provided.");

        RuleFor(x => x.NumberOfCoupons)
            .GreaterThan(0).WithMessage("At least one coupon must be created.");
    }
}

