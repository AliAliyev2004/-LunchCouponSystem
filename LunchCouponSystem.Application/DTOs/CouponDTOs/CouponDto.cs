using LunchCouponSystem.Application.DTOs.RestaurantDTOs;

namespace LunchCouponSystem.Application.DTOs.CouponDTOs;

public class CouponDto
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public List<RestaurantDto> Restaurants { get; set; } = new(); 
    public DateTime ExpiryDate { get; set; }
    public int CompanyId { get; set; }
    public bool IsUsed { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; }
    public DateTime? CreateDate { get; internal set; }
}