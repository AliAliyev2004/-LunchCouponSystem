
using LunchCouponSystem.Application.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace LunchCouponSystem.Infrastructure;
public class HttpUserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<HttpUserContext> _logger;

    private readonly int? _userId;
    private readonly int? _companyId;
    private readonly string? _role;

    public HttpUserContext(IHttpContextAccessor httpContextAccessor, ILogger<HttpUserContext> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;

        var user = _httpContextAccessor.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated != true)
        {
            _logger.LogWarning("User is not authenticated.");
            return;
        }

        _userId = GetUserId(user);
        _companyId = GetCompanyId(user);
        _role = GetUserRole(user);
    }

    public int? UserId => _userId;
    public int? CompanyId => _companyId;

    public int MustGetUserId()
    {
        return _userId ?? throw new UnauthorizedAccessException("User ID is missing.");
    }

    public int? MustGetCompanyId()
    {
        return _companyId; 
    }

    public string MustGetUserRole()
    {
        return _role ?? throw new UnauthorizedAccessException("User role is missing.");
    }


    private int? GetUserId(ClaimsPrincipal user)
    {
        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)
                    ?? user.FindFirst(JwtRegisteredClaimNames.Sub);

        if (idClaim == null || !int.TryParse(idClaim.Value, out var userId))
        {
            _logger.LogError("User ID claim not found or invalid: {Claim}", idClaim?.Value);
            return null;
        }

        return userId;
    }

    private int? GetCompanyId(ClaimsPrincipal user)
    {
        var companyClaim = user.FindFirst("CompanyId");
        if (companyClaim == null)
        {
            return null;
        }

        if (!int.TryParse(companyClaim.Value, out var companyId))
        {
            _logger.LogError("Invalid CompanyId format: {CompanyId}", companyClaim.Value);
            return null;
        }

        return companyId;
    }

    private string? GetUserRole(ClaimsPrincipal user)
    {
        return user.FindFirst(ClaimTypes.Role)?.Value;
    }
}
