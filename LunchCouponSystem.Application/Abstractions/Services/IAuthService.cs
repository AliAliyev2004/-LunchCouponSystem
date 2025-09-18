using LunchCouponSystem.Application.DTOs.Auth;
using LunchCouponSystem.Application.Validations.AuthValidations;
using LunchCouponSystem.Common.GlobalResponses;
using LunchCouponSystem.Common.GlobalResponses.Generics;

namespace LunchCouponSystem.Application.Abstractions.Services;

public interface IAuthService
{


    Task<Result> LoginAsync(LoginDto loginDto);
    Task<Result<AuthResponseDto>> RefreshTokenAsync(string refreshToken);
    Task<Result<AuthResponseDto>> SendConfirmEmailAsync(ConfirmEmailRequestDto dto);
    Task<Result<AuthResponseDto>> ConfirmEmailAsync(string token);
    Task<Result> ForgetPasswordAsync(ForgetPasswordRequestDto dto);
    Task<Result> ResetPasswordAsync(ResetPasswordRequestDto dto);

}

