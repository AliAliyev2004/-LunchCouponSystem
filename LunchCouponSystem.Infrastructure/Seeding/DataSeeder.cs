using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Enums;
using LunchCouponSystem.Domain.Interfaces;
using LunchCouponSystem.Infrastructure.Configurations;
using Microsoft.Extensions.Options;

namespace LunchCouponSystem.Infrastructure.Seeding;

public class DataSeeder
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AdminUserOptions _adminOptions;

    public DataSeeder(IUnitOfWork unitOfWork, IOptions<AdminUserOptions> adminOptions)
    {
        _unitOfWork = unitOfWork;
        _adminOptions = adminOptions.Value;
    }

    public async Task SeedAdminUserAsync()
    {
        var existingAdmin = await _unitOfWork.Users.GetAdminUserAsync();
        if (existingAdmin != null)
            return; 

        var adminUser = new User
        {
            Email = _adminOptions.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(_adminOptions.Password),
            Role = Role.Admin,
            Name = _adminOptions.Name,
            Surname = _adminOptions.Surname,
            UserName=_adminOptions.UserName
            
        };

        await _unitOfWork.Users.CreateUserAsync(adminUser);
        await _unitOfWork.CommitAsync();
    }
}
