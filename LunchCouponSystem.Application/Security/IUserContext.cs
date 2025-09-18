using LunchCouponSystem.Domain.Enums;

namespace LunchCouponSystem.Application.Security;

public interface IUserContext
{
    int? UserId { get; }
    int? CompanyId { get; } 
    int MustGetUserId();
    int? MustGetCompanyId();
    string MustGetUserRole();
}