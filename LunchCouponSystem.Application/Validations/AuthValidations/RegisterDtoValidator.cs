using FluentValidation;
using LunchCouponSystem.Application.DTOs.Auth;
using LunchCouponSystem.Domain.Enums;
using LunchCouponSystem.Domain.Interfaces;

namespace LunchCouponSystem.Application.Validations.AuthValidations;

public class RegisterDtoValidator : AbstractValidator<CreateUserDto>
{
    public RegisterDtoValidator(IUnitOfWork unitOfWork)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters.");

        RuleFor(x => x.Surname)
            .NotEmpty().WithMessage("Surname is required.")
            .MinimumLength(3).WithMessage("Surname must be at least 3 characters.");

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(4).WithMessage("Username must be at least 4 characters.")
            .MustAsync(async (username, ct) =>
            {
                var existingUser = await unitOfWork.Users.GetUserByUserNameAsync(username);
                return existingUser == null;
            }).WithMessage("Username is already taken.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Invalid role.")
            .Must(role => role != Role.Admin)
            .WithMessage("Admin role cannot be assigned during registration.");

           RuleFor(x => x.RestaurantId)
            .NotNull().WithMessage("RestaurantId is required for Cashier role.")
            .When(x => x.Role == Role.Cashier)
            .MustAsync(async (restaurantId, ct) =>
            {
                if (!restaurantId.HasValue) return false;
                return await unitOfWork.Restaurants.GetByIdAsync(restaurantId.Value) is not null;
            }).WithMessage("Invalid RestaurantId.")
            .When(x => x.Role == Role.Cashier);
    }
}
