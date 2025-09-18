using FluentValidation;
using LunchCouponSystem.Application.DTOs.Auth;
using LunchCouponSystem.Domain.Interfaces;
using System;

namespace LunchCouponSystem.Application.Validations.AuthValidations;

using FluentValidation;
using LunchCouponSystem.Application.Security;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator(IUnitOfWork unitOfWork, IUserContext userContext)
    {
        RuleFor(x => x.NewName)
            .MinimumLength(3).WithMessage("Name must be at least 3 characters long")
            .When(x => !string.IsNullOrEmpty(x.NewName)); 

        RuleFor(x => x.NewSurname)
            .MinimumLength(3).WithMessage("Surname must be at least 3 characters long")
            .When(x => !string.IsNullOrEmpty(x.NewSurname)); 

        RuleFor(x => x.NewUsername)
            .MinimumLength(3).WithMessage("Username must be at least 3 characters long")
            .MustAsync(async (username, cancellation) =>
            {
                var currentUserId = userContext.MustGetUserId();

                if (!string.IsNullOrEmpty(username))
                {
                    var existingUser = await unitOfWork.Users.GetUserByUserNameAsync(username);
                    return existingUser == null || existingUser.Id == currentUserId;
                }

                return true;
            }).WithMessage("Username is already taken")
            .When(x => !string.IsNullOrEmpty(x.NewUsername)); 

        RuleFor(x => x.NewPassword)
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long")
            .When(x => !string.IsNullOrEmpty(x.NewPassword)); 
    }
}
