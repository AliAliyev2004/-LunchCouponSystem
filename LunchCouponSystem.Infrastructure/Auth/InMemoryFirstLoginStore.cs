using LunchCouponSystem.Domain.Interfaces.Auth;

namespace LunchCouponSystem.Infrastructure.Auth
{
    public class InMemoryFirstLoginStore : IFirstLoginStore
    {
        private class TokenInfo
        {
            public string Token { get; set; }
            public DateTime ExpiresAt { get; set; }
        }

        private readonly Dictionary<string, TokenInfo> _tokens = new();
        private readonly object _lock = new();

        public Task SaveAsync(string userName, string token, int expiresInMinutes)
        {
            lock (_lock)
            {
                _tokens[userName] = new TokenInfo
                {
                    Token = token,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(expiresInMinutes)
                };
            }
            return Task.CompletedTask;
        }

        public Task<bool> IsValidAsync(string userName, string token)
        {
            lock (_lock)
            {
                if (!_tokens.TryGetValue(userName, out var info))
                    return Task.FromResult(false);

                return Task.FromResult(info.Token == token && info.ExpiresAt > DateTime.UtcNow);
            }
        }

        public Task InvalidateAsync(string userName)
        {
            lock (_lock)
            {
                _tokens.Remove(userName);
            }
            return Task.CompletedTask;
        }
    }
}
