using LunchCouponSystem.Domain.BaseEntities;

namespace LunchCouponSystem.Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; set; }
    public DateTime ExpiryDate { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime StartDate { get; set; }
    public bool IsUsed { get; set; }
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }

    public ICollection<CouponRestaurant> CouponRestaurants { get; set; } = new List<CouponRestaurant>();
}
