namespace LunchCouponSystem.Application.DTOs.Auth;

public class UpdateUserRequest
{
    public int Id { get; set; }
    public string NewName { get; set; }
    public string NewSurname { get; set; }
    public string NewUsername { get; set; }
    public string NewPassword { get; set; }
}