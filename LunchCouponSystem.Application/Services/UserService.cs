using FluentValidation;
using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.Auth;
using LunchCouponSystem.Application.DTOs.EmployeeDTOs;
using LunchCouponSystem.Application.Security;
using LunchCouponSystem.Common.GlobalResponses;
using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Enums;
using LunchCouponSystem.Domain.Interfaces;
using LunchCouponSystem.Domain.Interfaces.Repositories;
using LunchCouponSystem.Domain.Interfaces.Services;
using Mapster;

namespace LunchCouponSystem.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserContext _userContext;
    private readonly IValidator<CreateUserDto> _regsiterValidator;
    private readonly IValidator<UpdateUserRequest> _updateuservalidator;
    private readonly IJwtService _jwtService;
    public UserService(IUnitOfWork unitOfWork,IUserContext userContext, IValidator<CreateUserDto> regsiterValidator, IValidator<UpdateUserRequest> updateuservalidator, IJwtService jwtService)
    {
        _unitOfWork = unitOfWork;
        _userContext = userContext;
        _jwtService = jwtService;
        _regsiterValidator = regsiterValidator;
        _updateuservalidator = updateuservalidator;
    }

    public async Task<List<UserDto>> GetEmployeesByCompanyIdAsync()
    {
        if (!_userContext.CompanyId.HasValue)
        {
            throw new UnauthorizedAccessException("CompanyId not available");
        }

        var employees = await _unitOfWork.Users
            .GetEmployeesByCompanyIdAsync(_userContext.CompanyId.Value);

        return employees.Adapt<List<UserDto>>();
    }

    public async Task<Result> CreateUserAsync(CreateUserDto createUserDto)
    {
        var validationResult = await _regsiterValidator.ValidateAsync(createUserDto);
        if (!validationResult.IsValid)
        {
            return Result.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToArray(), 400);
        }

        var createdBy = _userContext.UserId;
        var creatorUser = await _unitOfWork.Users.GetByIdAsync(createdBy ?? 0);
        if (creatorUser == null)
            return Result.Failure("Creator user not found", 404);

        var user = new User
        {
            UserName =createUserDto.Username,
            Role = createUserDto.Role,
            Name = createUserDto.Name,
            Surname = createUserDto.Surname,
            IsRegisterCompleted = false,
            CreatedDate = DateTime.Now,
            CreatedBy = createdBy
        };

        if (createUserDto.Role == Role.Employee)
        {
            if (creatorUser.Role == Role.Admin && creatorUser.CompanyId.HasValue)
            {
                user.CompanyId = creatorUser.CompanyId;
            }
            else
            {
                return Result.Failure("Only Admins with CompanyId can register Employees.", 400);
            }
        }

        if (createUserDto.Role == Role.Cashier)
        {
            user.RestaurantId = createUserDto.RestaurantId;
        }

        var oneTimePasswordPassword = GeneratePassword();
        user.OneTimePassword = oneTimePasswordPassword;
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(oneTimePasswordPassword);

        await _unitOfWork.Users.CreateUserAsync(user);

        var accessToken = _jwtService.GenerateToken(user);

        await _unitOfWork.SaveChangesAsync();
        return Result.Success();


    }
    public async Task<Result> UpdateUserAsync(UpdateUserRequest request)
    {
        int userIdToUpdate = request.Id;
        var currentUserId = _userContext.MustGetUserId();


        var currentUser = await _unitOfWork.Users.GetByIdAsync(currentUserId);
        if (currentUser == null)
            return Result.Failure("Current user not found");

        var targetUser = await _unitOfWork.Users.GetByIdAsync(userIdToUpdate);
        if (targetUser == null)
            return Result.Failure("User to update not found");

        if (targetUser.Id != currentUserId)
        {
            if (currentUser.Role != Role.Admin)
                return Result.Failure("You are not authorized to update another user");

            if (targetUser.CompanyId != currentUser.CompanyId)
                return Result.Failure("Admin can only update users in their own company");

            if (!string.IsNullOrEmpty(request.NewPassword))
                return Result.Failure("Admin cannot change another user's password");
        }

        var validationResult = await _updateuservalidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return Result.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToArray(), 400);


        if (!string.IsNullOrEmpty(request.NewUsername))
            targetUser.UserName = request.NewUsername;

        if (!string.IsNullOrEmpty(request.NewName))
            targetUser.Name = request.NewName;

        if (!string.IsNullOrEmpty(request.NewSurname))
            targetUser.Surname = request.NewSurname;

        if (targetUser.Id == currentUserId && !string.IsNullOrEmpty(request.NewPassword))
            targetUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        targetUser.OneTimePassword = null;

        await _unitOfWork.CommitAsync();

        return Result.Success();
    }


    public async Task<List<UserDto>> GetUsersAndCashiersAsync()
    {
        if (!_userContext.CompanyId.HasValue)
        {
            throw new UnauthorizedAccessException("CompanyId not found");
        }

        int companyId = _userContext.CompanyId.Value;

        var users = await _unitOfWork.Users.GetEmployeesByCompanyIdAsync(companyId);

        var cashiers = await _unitOfWork.Users.GetCashiersCreatedByAsync(companyId);

        var allUsers = users.Concat(cashiers)
                             .GroupBy(u => u.Id)  
                             .Select(g => g.First()) 
                             .ToList();

        return allUsers.Adapt<List<UserDto>>();
    }







    private string GeneratePassword()
    {
        
     Random random = new Random();
     string uppercaseLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
     string lowercaseLetters = "abcdefghijklmnopqrstuvwxyz";
     string digits = "0123456789";
     string specialCharacters = "!@#$%&*()[]{}?";
        
        
        
        
        // First character must be a letter (uppercase or lowercase)
        char firstChar = (random.Next(2) == 0)
            ? uppercaseLetters[random.Next(uppercaseLetters.Length)]
            : lowercaseLetters[random.Next(lowercaseLetters.Length)];

        // Ensure at least one of each required type is present
        char oneUpper = uppercaseLetters[random.Next(uppercaseLetters.Length)];
        char oneLower = lowercaseLetters[random.Next(lowercaseLetters.Length)];
        char oneDigit = digits[random.Next(digits.Length)];
        char oneSpecial = specialCharacters[random.Next(specialCharacters.Length)];

        // Remaining characters (11 - 1(first char) - 4(mandatory)) = 6
        string allCharacters = uppercaseLetters + lowercaseLetters + digits + specialCharacters;
        var remainingChars = new char[6];
        for (int i = 0; i < remainingChars.Length; i++)
        {
            remainingChars[i] = allCharacters[random.Next(allCharacters.Length)];
        }

        // Shuffle all the characters (except firstChar)
        var passwordBody = new string(new[] { oneUpper, oneLower, oneDigit, oneSpecial }
            .Concat(remainingChars)
            .OrderBy(_ => random.Next())
            .ToArray());

        return firstChar + passwordBody;
    }

    
}
