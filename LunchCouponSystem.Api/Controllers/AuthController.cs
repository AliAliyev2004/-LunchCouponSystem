
using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.Auth;
using LunchCouponSystem.Application.Services;
using LunchCouponSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunchCouponSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail(string token)
    {
        var result = await _authService.ConfirmEmailAsync(token);

        if (result.IsSuccess)
        {
            return Ok("Email has been confirmed.");
        }

        return StatusCode(result.StatusCode, result.Errors);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (result.IsSuccess)
            return Ok(result);

        return StatusCode(result.StatusCode,result.Errors);
    }


    [HttpPost("send-confirm-email")]
    public async Task<IActionResult> SendConfirmEmail(ConfirmEmailRequestDto dto)
    {
        var result = await _authService.SendConfirmEmailAsync(dto);

        if (result.IsSuccess)
        {
            return Ok("Confirmation link has been sent to the email address.");
        }

        return StatusCode(result.StatusCode, result.Errors);
    }


    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.RefreshToken))
            return BadRequest("Refresh token is required");

        var result = await _authService.RefreshTokenAsync(request.RefreshToken);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { Errors = result.Errors });

        return StatusCode(result.StatusCode, result.Data);
    }
    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordRequestDto dto)
    {
        var result = await _authService.ForgetPasswordAsync(dto);
        return result.IsSuccess ? Ok() : StatusCode(result.StatusCode,result.Errors);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto dto)
    {
        var result = await _authService.ResetPasswordAsync(dto);
        return result.IsSuccess ? Ok() : StatusCode(result.StatusCode, result.Errors);
    }


}