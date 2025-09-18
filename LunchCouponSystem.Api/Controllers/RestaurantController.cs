using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.RestaurantDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunchCouponSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class RestaurantController : ControllerBase
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantController(IRestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {
            var result = await _restaurantService.GetAllAsync(pageNumber, pageSize);
            return StatusCode(result.StatusCode, result.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _restaurantService.GetByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RestaurantCreateDto dto)
        {
            var result = await _restaurantService.CreateAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] RestaurantDto dto)
        {
            var result = await _restaurantService.UpdateAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _restaurantService.DeleteAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("by-company")]
        public async Task<IActionResult> GetAllRestaurantsByCompany(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var result = await _restaurantService.GetAllRestaurantsByCompanyAsync(pageNumber, pageSize);
                if (result.Data != null)
                {
                    return StatusCode(result.StatusCode,result.Data);  
                }

                return NotFound();  
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });  
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal Server Error", details = ex.Message });  
            }
        }

    }

}
