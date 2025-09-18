using FluentValidation;
using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.Auth;
using LunchCouponSystem.Application.Security;
using LunchCouponSystem.Common.GlobalResponses;
using LunchCouponSystem.Common.GlobalResponses.Generics;
using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Enums;
using LunchCouponSystem.Domain.Interfaces;
using LunchCouponSystem.Domain.Interfaces.Auth;
using LunchCouponSystem.Domain.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace LunchCouponSystem.Application.Services;
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly IUserContext _userContext;
    private readonly IFirstLoginStore _firstLoginStore;
    private readonly IValidator<CreateUserDto> _regsiterValidator;
    private readonly IValidator<UpdateUserRequest> _updateuservalidator;
    private readonly IValidator<LoginDto> _loginvalidator;

    public AuthService(IUnitOfWork unitOfWork, IJwtService jwtService, IEmailService emailService, IConfiguration configuration, IUserContext userContext, IFirstLoginStore firstLoginStore, IValidator<CreateUserDto> regsiterValidator, IValidator<UpdateUserRequest> updateuservalidator, IValidator<LoginDto> loginvalidator)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _emailService = emailService;
        _configuration = configuration;
        _userContext = userContext;
        _firstLoginStore = firstLoginStore;
        _regsiterValidator = regsiterValidator;
        _updateuservalidator = updateuservalidator;
        _loginvalidator = loginvalidator;
    }

    public async Task<Result> LoginAsync(LoginDto loginDto)
    {
        var validationResult = await _loginvalidator.ValidateAsync(loginDto);
        if (!validationResult.IsValid)
        {
            return Result.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToArray(), 400);
        }

        var user = await _unitOfWork.Users.GetUserByUserNameAsync(loginDto.Username);
        if (user == null)
            return Result.Failure("User not found");

        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);
        if (!isPasswordValid)
            return Result.Failure("Invalid password");

        if (!user.IsRegisterCompleted)
        {
            var firstLoginToken = Guid.NewGuid().ToString();
            await _firstLoginStore.SaveAsync(user.UserName, firstLoginToken, expiresInMinutes: 15);

            return Result<AuthResponseDto>.Success(new AuthResponseDto
            {
                FirstLogin = true,
                UserName = user.UserName,
                FirstLoginToken = firstLoginToken
            });
        }

      

        var accessToken = _jwtService.GenerateToken(user);
        var refreshToken = Guid.NewGuid().ToString();

        await _unitOfWork.RefreshTokens.SaveRefreshTokenAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsActive = true
        });
        await _unitOfWork.SaveChangesAsync();

        return Result<AuthResponseDto>.Success(new AuthResponseDto
        {
            Id= user.Id,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            Role = user.Role,
            UserName = user.UserName,
            IsPasswordChanged=user.OneTimePassword == null,
            CompanyId=user.CompanyId
        });
    }


    public async Task<Result<AuthResponseDto>> SendConfirmEmailAsync(ConfirmEmailRequestDto dto)
    {
        if (!await _firstLoginStore.IsValidAsync(dto.UserName, dto.FirstLoginToken))
            return Result<AuthResponseDto>.Failure("Session expired or invalid");

        var user = await _unitOfWork.Users.GetUserByUserNameAsync(dto.UserName);
        if (user == null)
            return Result<AuthResponseDto>.Failure("User not found.");

        var existingUserByEmail = await _unitOfWork.Users.GetUserByEmailAsync(dto.Email);
        if (existingUserByEmail != null && existingUserByEmail.Id != user.Id)
        {
            return Result<AuthResponseDto>.Failure("This email is already in use by another user.");
        }
        user.Email = dto.Email;
        user.ConfirmToken = Guid.NewGuid().ToString();
        var domain = _configuration["EmailSetting:Domain"];
        var link = $"{domain}/confirm-account/{user.ConfirmToken}";
        var htmlMsg = $"Click <a href='{link}'>here</a> to confirm your email.";

        await _emailService.SendEmailAsync(htmlMsg, dto.Email);
        await _unitOfWork.SaveChangesAsync();

        return Result<AuthResponseDto>.Success(new AuthResponseDto());
    }


    public async Task<Result<AuthResponseDto>> ConfirmEmailAsync(string token)
    {
        var user = await _unitOfWork.Users.GetByConfirmTokenAsync(token);
        if (user == null)
            return Result<AuthResponseDto>.Failure("Invalid token.");

        user.IsRegisterCompleted = true;
        user.ConfirmToken = null;
        await _unitOfWork.SaveChangesAsync();

        return Result<AuthResponseDto>.Success(new AuthResponseDto());
    }
    public async Task<Result<AuthResponseDto>> RefreshTokenAsync(string refreshToken)
    {
        var tokenEntity = await _unitOfWork.RefreshTokens.GetRefreshTokenAsync(refreshToken);

        if (tokenEntity == null || !tokenEntity.IsActive || tokenEntity.ExpiresAt < DateTime.UtcNow)
            return Result<AuthResponseDto>.Failure("Invalid or expired refresh token");

        var user = await _unitOfWork.Users.GetByIdAsync(tokenEntity.UserId);

        if (user == null)
            return Result<AuthResponseDto>.Failure("User not found");

        var newAccessToken = _jwtService.GenerateToken(user);
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        tokenEntity.IsActive = false;

        var newTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsActive = true
        };

        await _unitOfWork.RefreshTokens.SaveRefreshTokenAsync(newTokenEntity);
        return Result<AuthResponseDto>.Success(new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            Role=user.Role
        });
    }

    public async Task<Result> ForgetPasswordAsync(ForgetPasswordRequestDto dto)
    {
        var user = await _unitOfWork.Users.GetUserByEmailAsync(dto.Email);
        if (user == null)
            return Result.Failure("User not found with this email.");

        var resetToken = Guid.NewGuid().ToString();
        user.PasswordResetToken = resetToken;
        user.PasswordResetTokenExpires = DateTime.UtcNow.AddHours(1); 

        await _unitOfWork.CommitAsync();
        var domain = _configuration["EmailSetting:Domain"];
        var resetLink = $"{domain}/forger-password/{resetToken}";
        var htmlMessage = $"Click <a href='{resetLink}'>here</a> to reset your password.";

        await _emailService.SendEmailAsync( htmlMessage, user.Email);

        return Result<AuthResponseDto>.Success(new AuthResponseDto());
    }


    public async Task<Result> ResetPasswordAsync(ResetPasswordRequestDto dto)
    {
        var user = await _unitOfWork.Users.GetUserByResetTokenAsync(dto.Token);
        if (user == null || user.PasswordResetTokenExpires < DateTime.UtcNow)
            return Result.Failure("Invalid or expired token.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpires= null;

        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return Result<AuthResponseDto>.Success(new AuthResponseDto());
    }

    //public async  Task<Result> UpdateUserAsync(UpdateUserRequest request)
    //{
    //    var validationResult = await _updateuservalidator.ValidateAsync(request);
    //    if (!validationResult.IsValid)
    //    {
    //        //return Result.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToArray(), 400);
    //    }

    //    var currentUserId = _userContext.MustGetUserId();
    //    var user = await _unitOfWork.Users.GetByIdAsync(currentUserId);

    //    if (user == null)
    //    {
    //        return Result.Failure("User not found");
    //    }

    //    if (!string.IsNullOrEmpty(request.NewUsername))
    //    {
    //        user.UserName = request.NewUsername;
    //    }

    //    if (!string.IsNullOrEmpty(request.NewPassword))
    //    {
    //        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
    //    }

    //    await _unitOfWork.CommitAsync();

    //    return Result.Success();
    //}

}

