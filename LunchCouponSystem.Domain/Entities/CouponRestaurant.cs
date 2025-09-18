using LunchCouponSystem.Domain.BaseEntities;

namespace LunchCouponSystem.Domain.Entities;

public class CouponRestaurant : BaseEntity
{

    public int CouponId { get; set; }
    public int RestaurantId { get; set; }

    public Coupon Coupon { get; set; }
    public Restaurant Restaurant { get; set; }
}
