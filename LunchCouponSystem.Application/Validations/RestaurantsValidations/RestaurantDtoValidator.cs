using FluentValidation;
using LunchCouponSystem.Application.DTOs.CompanyDTOs;
using LunchCouponSystem.Application.DTOs.RestaurantDTOs;

namespace LunchCouponSystem.Application.Validations.RestaurantsValidations;

public class RestaurantDtoValidator : AbstractValidator<RestaurantDto>
{
    public RestaurantDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be greater than 0");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");
    }
}