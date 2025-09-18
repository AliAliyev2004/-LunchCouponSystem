using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace LunchCouponSystem.Infrastructure.Repositories;

public class RestaurantRepository:IRestaurantRepository
{
    
        private readonly AppDbContext _context;

        public RestaurantRepository(AppDbContext context)
        {
            _context = context;
        }

    public async Task<IEnumerable<Restaurant>> GetAllRestaurantsByCompanyAsync(int companyId)
    {
        return await _context.Restaurants
            .Where(r => r.RestaurantCompanies.Any(rc => rc.CompanyId == companyId))
            .ToListAsync();
    }
    public async Task<Restaurant> AddAsync(Restaurant restaurant)
        {
            await _context.Restaurants.AddAsync(restaurant);
            await _context.SaveChangesAsync();
            return restaurant; 
        }

        public async Task<bool> DeleteAsync(int restaurantId)
        {
            var restaurant = await _context.Restaurants.FindAsync(restaurantId);
            if (restaurant == null)
                return false; 

            _context.Restaurants.Remove(restaurant);
            await _context.SaveChangesAsync();
            return true; 
        }

    public async Task<Restaurant?> GetByIdAsync(int id)
    {
        return await _context.Restaurants.FindAsync(id);
    }

    public async Task UpdateAsync(Restaurant restaurant)
    {
        _context.Restaurants.Update(restaurant);
    }

    public async Task<List<Restaurant>> GetAllAsync()
    {
        return await _context.Restaurants.ToListAsync();
    }

    public async Task<Restaurant?> GetByNameAsync(string name)
    {
        return await _context.Restaurants.FirstOrDefaultAsync(c => c.Name == name);
    }
}

