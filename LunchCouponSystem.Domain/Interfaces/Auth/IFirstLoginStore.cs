namespace LunchCouponSystem.Domain.Interfaces.Auth
{
    public interface IFirstLoginStore
    {
        Task SaveAsync(string userName, string token, int expiresInMinutes);
        Task<bool> IsValidAsync(string userName, string token);
        Task InvalidateAsync(string userName);
    }
}
