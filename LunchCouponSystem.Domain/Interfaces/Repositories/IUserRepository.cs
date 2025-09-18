using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Enums;
using System.Linq.Expressions;

namespace LunchCouponSystem.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User> GetByIdAsync(int id);
    Task<IEnumerable<User>> GetAllAsync();
    Task<User> GetUserByEmailAsync(string email);
    Task<IEnumerable<User>> GetUsersByRoleAsync(Role role);
    Task CreateUserAsync(User user);  
    Task<User> LoginAsync(string email, string password);  
    Task UpdateAsync(User user);
    Task DeleteAsync(User user);
    Task<IEnumerable<User>> FindAsync(Expression<Func<User, bool>> predicate);
    Task<bool> IsEmailUniqueAsync(string email);
    Task<User?> GetAdminUserAsync();
    Task<List<User>> GetEmployeesByCompanyIdAsync(int companyId);
    Task<User> GetUserByUserNameAsync(string username);
    Task AddAsync(User user);
    Task<List<User>> GetCashiersCreatedByAsync(int companyId);
    Task<User> GetByConfirmTokenAsync(string token);
    Task<User> GetUserByResetTokenAsync(string token);

   
}
