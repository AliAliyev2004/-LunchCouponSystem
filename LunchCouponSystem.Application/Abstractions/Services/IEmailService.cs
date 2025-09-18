namespace LunchCouponSystem.Application.Abstractions.Services;

public interface IEmailService
{
    Task SendEmailAsync(string text, string emailAddress);
}
