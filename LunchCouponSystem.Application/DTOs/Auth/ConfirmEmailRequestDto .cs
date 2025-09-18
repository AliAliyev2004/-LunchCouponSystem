namespace LunchCouponSystem.Application.DTOs.Auth;

public class ConfirmEmailRequestDto
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string FirstLoginToken { get; set; }
}