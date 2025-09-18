using LunchCouponSystem.Domain.BaseEntities;

namespace LunchCouponSystem.Domain.Entities;

public class Company : BaseEntity
{
    public string Name { get; set; }
    public ICollection<User> Users { get; set; }
    public ICollection<RestaurantCompany> RestaurantCompanies { get; set; }
}