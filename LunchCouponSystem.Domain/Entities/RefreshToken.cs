using LunchCouponSystem.Domain.BaseEntities;

namespace LunchCouponSystem.Domain.Entities;
public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
}
