using FluentValidation;
using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.Auth;
using LunchCouponSystem.Application.DTOs.CouponDTOs;
using LunchCouponSystem.Application.Mappings;
using LunchCouponSystem.Application.Security;
using LunchCouponSystem.Application.Services;
using LunchCouponSystem.Application.Validations.AuthValidations;
using LunchCouponSystem.Application.Validations.CompaniesValidations;
using LunchCouponSystem.Application.Validations.CouponsValidations;
using LunchCouponSystem.DAL.MySql.UnitOfWork.MySqlUnitOfWork;
using LunchCouponSystem.Domain.Interfaces;
using LunchCouponSystem.Domain.Interfaces.Repositories;
using LunchCouponSystem.Domain.Interfaces.Services;
using LunchCouponSystem.Infrastructure.Repositories;
using LunchCouponSystem.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using LunchCouponSystem.Application.DTOs.CompanyDTOs;
using LunchCouponSystem.Application.DTOs.RestaurantDTOs;
using LunchCouponSystem.Application.Validations.RestaurantsValidations;
using LunchCouponSystem.Infrastructure.Seeding;
using Serilog;
using LunchCouponSystem.Domain.Interfaces.Auth;
using LunchCouponSystem.Infrastructure.Auth;

namespace LunchCouponSystem.Infrastructure;

public static class DependencyInjections
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        services.AddScoped<IUserContext, HttpUserContext>();
        services.AddHttpContextAccessor();

        services.AddScoped<IUnitOfWork, UnitOfWork>(opt =>
        {
            var dbContext = opt.GetRequiredService<AppDbContext>();
            var userContext = opt.GetRequiredService<IUserContext>();
            return new UnitOfWork( dbContext, userContext);
        });

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IEmailService, EmailService>();


        services.AddSingleton<IFirstLoginStore, InMemoryFirstLoginStore>();


        services.AddSingleton(Log.Logger);

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services
            .AddRepositories()
            .AddServices()
            .AddValidators();

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        MappingConfig.RegisterMappings();
        // Repository 
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICouponRedemptionRepository, CouponRedemptionRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();

     


        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        // Services
        services.AddScoped<ICouponService, CouponService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICouponRedemptionService, CouponRedemptionService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IRestaurantService, RestaurantService>();
        services.AddScoped<IUserService, UserService>();



        return services;
    }

    private static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddScoped<IValidator<CouponCreateDto>, CouponCreateDtoValidator>();
        services.AddScoped<IValidator<LoginDto>, LoginDtoValidator>();
        services.AddScoped<IValidator<CreateUserDto>, RegisterDtoValidator>();
        services.AddScoped<IValidator<CompanyCreateDto>, CompanyCreateDtoValidator>();
        services.AddScoped<IValidator<CompanyDto>, CompanyDtoValidator>();
        services.AddScoped<IValidator<RestaurantCreateDto>, RestaurantCreateDtoValidator>();
        services.AddScoped<IValidator<RestaurantDto>, RestaurantDtoValidator>();
        services.AddScoped<IValidator<UpdateUserRequest>,UpdateUserRequestValidator>();
        services.AddScoped<DataSeeder>();


        return services;
    }
}
