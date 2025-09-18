namespace LunchCouponSystem.Application.DTOs.CouponDTOs;
public class CouponCreateDto
{
    public List<int> EmployeeId{ get; set; } 
    public List<int> RestaurantId { get; set; } 
    public DateTime ExpiryDate { get; set; }
    public int NumberOfCoupons { get; set; }
    public DateTime StartDate { get; set; }
}
