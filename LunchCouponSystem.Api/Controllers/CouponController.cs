using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.CouponDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LunchCouponSystem.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CouponController : ControllerBase
{
    private readonly ICouponService _couponService;

    public CouponController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    [HttpGet("")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> GetCoupons([FromQuery] int companyId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (User.IsInRole("Admin"))
        {
            var result = await _couponService.GetAllByCompanyAsync(companyId, pageNumber, pageSize);
            if (!result.IsSuccess || result.Data == null || !result.Items.Any())
            {
                return NotFound("No coupons found for the provided company.");
            }
            return Ok(new
            {
                Items = result.Items,
                TotalCount = result.Data.TotalCount,
                PageNumber = result.Data.PageNumber,
                PageSize = result.Data.PageSize,
                TotalPages = result.Data.TotalPages
            });
        }
        else
        {
            var result = await _couponService.GetCouponsByUserAsync(userId, pageNumber, pageSize);
            if (!result.IsSuccess || result.Data == null || !result.Items.Any())
            {
                return NotFound("No coupons found for the provided user.");
            }
            return Ok(new
            {
                Items = result.Items,
                TotalCount = result.Data.TotalCount,
                PageNumber = result.Data.PageNumber,
                PageSize = result.Data.PageSize,
                TotalPages = result.Data.TotalPages
            });
        }
    }

    [HttpPost("")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCoupon([FromBody] CouponCreateDto dto)
    {
        if (dto == null)
        {
            return BadRequest("Coupon data is required.");
        }

        var result = await _couponService.AddBulkAsync(dto);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Errors);
        }

        return StatusCode(201);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCoupon(int id)
    {
        var result = await _couponService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            return result.StatusCode switch
            {
               400 => BadRequest(result.Errors),
                404 => NotFound(result.Errors),
                _ => StatusCode(result.StatusCode, result.Errors)
            };
        }

        return Ok("Coupon deleted successfully.");
    }
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> GetCouponById(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (User.IsInRole("Admin"))
        {
            var result = await _couponService.GetByIdAsync(id);
            if (!result.IsSuccess || result.Data == null)
            {
                return NotFound("Coupon not found.");
            }
            return Ok(result.Data);
        }

        var userCouponsResult = await _couponService.GetCouponsByUserAsync(userId, 1, 1);
        if (!userCouponsResult.IsSuccess || !userCouponsResult.Items.Any())
        {
            return Unauthorized("You can only access your own coupons.");
        }

        return Ok(userCouponsResult.Items.First());
    }

    [HttpGet("user/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetCouponsByUser(int id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _couponService.GetCouponsByUserAsync(id, pageNumber, pageSize);

        if (!result.IsSuccess)
        {
            return StatusCode(result.StatusCode, result.Errors);
        }

        if (result.Data == null || !result.Items.Any())
        {
            return NotFound("No coupons found for the specified user.");
        }

        return Ok(new
        {
            Items = result.Items,
            TotalCount = result.Data.TotalCount,
            PageNumber = result.Data.PageNumber,
            PageSize = result.Data.PageSize,
            TotalPages = result.Data.TotalPages
        });
    }


    [HttpGet("valid")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> GetValidCoupons([FromQuery] int companyId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var currentDate = DateTime.Now;
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        if (User.IsInRole("Admin"))
        {
            var result = await _couponService.GetValidCouponsAsync(companyId, currentDate);
            if (!result.IsSuccess || result.Data == null || !result.Data.Any())
            {
                return NotFound("No valid coupons found.");
            }
            return Ok(new { Items = result.Data });
        }
        else
        {
            var result = await _couponService.GetCouponsByUserAsync(userId, pageNumber, pageSize);
            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result.Errors);
            }
            if (result.Data == null || !result.Items.Any())
            {
                return NotFound("No valid coupons found.");
            }
            return Ok(new
            {
                Items = result.Items,
                TotalCount = result.Data.TotalCount,
                PageNumber = result.Data.PageNumber,
                PageSize = result.Data.PageSize,
                TotalPages = result.Data.TotalPages
            });
        }
    }

    [HttpGet("redeemed")]
    public async Task<IActionResult> GetRedeemedCoupons([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _couponService.GetRedeemedCouponsAsync(pageNumber, pageSize);

        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result.Data);

        return Ok(result.Data);

    }
}