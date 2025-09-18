using LunchCouponSystem.Domain.BaseEntities;
using LunchCouponSystem.Domain.Enums;

namespace LunchCouponSystem.Domain.Entities;

public class User : BaseEntity
{
    public string? UserName { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? Email { get; set; }
    public Role Role{ get; set; } 
    public int? CompanyId { get; set; }
    public string PasswordHash { get; set; }
    public string? OneTimePassword { get; set; }
    public Company Company { get; set; }
    public int? RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; }
    public bool IsRegisterCompleted { get; set; } = false;
    public string? ConfirmToken { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpires { get; set; }
}