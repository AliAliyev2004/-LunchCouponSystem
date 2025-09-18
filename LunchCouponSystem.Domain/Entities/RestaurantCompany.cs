using LunchCouponSystem.Domain.BaseEntities;

namespace LunchCouponSystem.Domain.Entities;

public class RestaurantCompany:BaseEntity
{
    public int RestaurantId { get; set; }  
    public int CompanyId { get; set; }    


    public Restaurant Restaurant { get; set; }
    public Company Company { get; set; }
}
