using LunchCouponSystem.Domain.BaseEntities;

namespace LunchCouponSystem.Domain.Entities;

public class Restaurant : BaseEntity
{
    public string Name { get; set; }
    public string Location { get; set; }

    public int? UserId { get; set; }
    public User User { get; set; }
    public ICollection<RestaurantCompany> RestaurantCompanies { get; set; }
    public List<CouponRestaurant> CouponRestaurants { get; set; }

}