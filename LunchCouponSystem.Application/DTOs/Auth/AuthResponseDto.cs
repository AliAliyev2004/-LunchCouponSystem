using LunchCouponSystem.Domain.Enums;

namespace LunchCouponSystem.Application.DTOs.Auth;

public class AuthResponseDto
{
    public int Id { get; set; }
    public bool IsPasswordChanged { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public Role Role { get; set; }

    public bool FirstLogin { get; set; }
    public string UserName { get; set; }
    public string FirstLoginToken { get; set; }
    public int? CompanyId { get; set; }
}