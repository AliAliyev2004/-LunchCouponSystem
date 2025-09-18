using LunchCouponSystem.Domain.Entities;

namespace LunchCouponSystem.Domain.Interfaces.Repositories;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(int id);
    Task<List<Company>> GetAllAsync();
    Task AddAsync(Company company);
    Task UpdateAsync(Company company);
    Task DeleteAsync(Company company);
    Task<Company?> GetByNameAsync(string name);
}
