using LunchCouponSystem.Domain.BaseEntities;

namespace LunchCouponSystem.Domain.Entities;

public class CouponRedemption : BaseEntity
{
    public int CouponId { get; set; }
    public int CashierId { get; set; }
    public User Cashier { get; set; }
    public DateTime RedeemedAt { get; set; }
    public int RestaurantId { get; set; }
    public Coupon Coupon { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
}