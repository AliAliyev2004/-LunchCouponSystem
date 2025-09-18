using FluentValidation;
using LunchCouponSystem.Application.DTOs.CompanyDTOs;

namespace LunchCouponSystem.Application.Validations.CompaniesValidations;

public class CompanyCreateDtoValidator : AbstractValidator<CompanyCreateDto>
{
    public CompanyCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters");
    }
}