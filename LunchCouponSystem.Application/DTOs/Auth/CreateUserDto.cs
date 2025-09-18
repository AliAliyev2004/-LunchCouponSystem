using LunchCouponSystem.Application.Validations.AuthValidations;
using LunchCouponSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace LunchCouponSystem.Application.DTOs.Auth;


public class CreateUserDto
{
    public string Name { get; set; } = null!;
    public string Surname { get; set; }
    public string Username { get; set; }  
    public Role Role { get; set; }
    public int? RestaurantId { get; set; }
}

