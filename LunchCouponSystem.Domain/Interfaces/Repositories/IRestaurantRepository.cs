using LunchCouponSystem.Domain.Entities;

namespace LunchCouponSystem.Domain.Interfaces.Repositories;

public interface IRestaurantRepository
{
    Task<IEnumerable<Restaurant>> GetAllRestaurantsByCompanyAsync(int companyId);
    Task<Restaurant> AddAsync(Restaurant restaurant);
    Task<bool> DeleteAsync(int restaurantId);
    Task UpdateAsync(Restaurant restaurant);
    Task<Restaurant?> GetByIdAsync(int id);
    Task<List<Restaurant>> GetAllAsync();
    Task<Restaurant?> GetByNameAsync(string name);
}