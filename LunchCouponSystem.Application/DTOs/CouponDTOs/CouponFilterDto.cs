namespace LunchCouponSystem.Application.DTOs.CouponDTOs;

public class CouponFilterDto
{
    public int? UserId { get; set; }
    public int? CompanyId { get; set; }
    public bool? IsUsed { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public int? RestaurantId { get; set; }
    public int PageNumber { get; set; } = 1;  
    public int PageSize { get; set; } = 10;
}
