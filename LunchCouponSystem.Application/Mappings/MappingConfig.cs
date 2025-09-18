using LunchCouponSystem.Application.DTOs.CompanyDTOs;
using LunchCouponSystem.Application.DTOs.CouponDTOs;
using LunchCouponSystem.Application.DTOs.EmployeeDTOs;
using LunchCouponSystem.Application.DTOs.RestaurantDTOs;
using LunchCouponSystem.Domain.Entities;
using Mapster;

namespace LunchCouponSystem.Application.Mappings;

public static class MappingConfig
{
    public static void RegisterMappings()
    {
        //Coupon
        TypeAdapterConfig<Coupon, CouponDto>.NewConfig()
            .Map(dest => dest.Code, src => src.Code)
            .Map(dest => dest.ExpiryDate, src => src.ExpiryDate)
            .Map(dest => dest.IsUsed, src => src.IsUsed);

        
        //CouponRedemption
        TypeAdapterConfig<CouponCreateDto, Coupon>.NewConfig()
        
            .Map(dest => dest.ExpiryDate, src => src.ExpiryDate);
        TypeAdapterConfig<CouponRedemption, CouponRedemptionDto>.NewConfig();



        //Company
        TypeAdapterConfig<Company, CompanyDto>.NewConfig()
           .Map(dest => dest.Id, src => src.Id)
           .Map(dest => dest.Name, src => src.Name);

        TypeAdapterConfig<CompanyCreateDto, Company>.NewConfig()
            .Map(dest => dest.Name, src => src.Name);

        //Restaurant
        TypeAdapterConfig<Restaurant, RestaurantDto>.NewConfig()
         .Map(dest => dest.Id, src => src.Id)
         .Map(dest => dest.Name, src => src.Name).Map(dest => dest.Location, src => src.Location);

        TypeAdapterConfig<RestaurantCreateDto, Restaurant>.NewConfig()
            .Map(dest => dest.Name, src => src.Name).Map(dest => dest.Location, src => src.Location);

        TypeAdapterConfig<User, UserDto>.NewConfig()
    .Map(dest => dest.FullName, src => $"{src.Name} {src.Surname}");

    }
}
