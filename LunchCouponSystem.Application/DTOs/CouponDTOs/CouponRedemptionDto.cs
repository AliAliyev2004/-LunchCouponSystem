namespace LunchCouponSystem.Application.DTOs.CouponDTOs;

public class CouponRedemptionDto
{
    public int Id { get; set; }
    public int CouponId { get; set; }
    public int UserId { get; set; }
    public int CashierId { get; set; }
    public DateTime RedeemedAt { get; set; }
    public int RestaurantId { get; set; }


}
