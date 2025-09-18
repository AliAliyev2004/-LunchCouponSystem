using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.Auth;
using LunchCouponSystem.Application.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunchCouponSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IUserContext _userContext;

    public UserController(IUserService userService, IUserContext userContext)
    {
        _userService = userService;
        _userContext = userContext;
    }

    [Authorize]
    [HttpPut()] 
    public async Task<IActionResult> UpdateUser( [FromBody] UpdateUserRequest request)
    {
        var result = await _userService.UpdateUserAsync(request);

        if (result.IsSuccess)
        {
            return Ok(result);
        }

        return StatusCode(result.StatusCode, result.Errors);
    }



    [Authorize(Roles = "Admin")]
    [HttpPost()]
    public async Task<IActionResult> Register([FromBody] CreateUserDto registerDto)
    {
        var result = await _userService.CreateUserAsync(registerDto);

        if (result.IsSuccess)
        {

            return Ok(result);
        }

        return StatusCode(result.StatusCode, result.Errors);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("employees")]
    public async Task<IActionResult> GetEmployeesByCompanyId()
    {
        var result = await _userService.GetEmployeesByCompanyIdAsync();
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("users")]
    public async Task<IActionResult> GetUsersAndCashiers()
    {
        var result = await _userService.GetUsersAndCashiersAsync();
        return Ok(result);
    }

}