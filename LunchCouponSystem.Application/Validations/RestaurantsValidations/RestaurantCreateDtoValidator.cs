using FluentValidation;
using LunchCouponSystem.Application.DTOs.RestaurantDTOs;

namespace LunchCouponSystem.Application.Validations.RestaurantsValidations;

public class RestaurantCreateDtoValidator : AbstractValidator<RestaurantCreateDto>
{
    public RestaurantCreateDtoValidator()
    {
        RuleFor(x=>x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(20).WithMessage("Name must not exceed 20 characters");
        RuleFor(x => x.Location)
           .NotEmpty().WithMessage("Location is required")
           .MaximumLength(40).WithMessage("Location must not exceed 40 characters");
    }
}