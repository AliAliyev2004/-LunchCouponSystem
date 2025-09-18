using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LunchCouponSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CouponRedemptionController : ControllerBase
{
    private readonly ICouponRedemptionService _service;
    private readonly ILogger<CouponRedemptionController> _logger;
    public CouponRedemptionController(ICouponRedemptionService service, ILogger<CouponRedemptionController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet("redemptions")]
    public async Task<IActionResult> GetAllRedemptions([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _service.GetAllAsync(pageNumber, pageSize);

        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result); 

        return Ok(result.Data); 
    }



    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            return StatusCode(result.StatusCode, new { Errors = result.Errors });
        }

        return Ok(result.Data);
    }


    [HttpGet("coupon/{id}")]
    [Authorize(Roles = "Admin, Employee")]
    public async Task<IActionResult> GetByCouponId(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            return StatusCode(result.StatusCode, new { Errors = result.Errors });
        }

        var redemption = result.Data;
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (User.IsInRole("Employee") && redemption.UserId != userId)
        {
            return Unauthorized("You can only access your own redemption records.");
        }

        return Ok(redemption);
    }

    [HttpPost("redeem/{couponCode}")]
    [Authorize(Roles = "Cashier")]
    public async Task<IActionResult> RedeemCoupon(string couponCode)
    {
        var result = await _service.RedeemCouponAsync(couponCode);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Coupon redeem not received.: {Code}, Reason: {Errors}", couponCode, string.Join(", ", result.Errors));
            return BadRequest(result.Errors);
        }

        var (fileBytes, fileName) = result.Data;

        return File(fileBytes, "text/plain", fileName); 
    }

}
