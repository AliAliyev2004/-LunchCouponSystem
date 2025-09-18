namespace LunchCouponSystem.Infrastructure.Configurations;

public class AdminUserOptions
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
}
