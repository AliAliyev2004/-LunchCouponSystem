using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LunchCouponSystem.Infrastructure.Repositories;

public class CompanyRepository:ICompanyRepository
{
    private readonly AppDbContext _context;

    public CompanyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Company company)
    {
        await _context.Companies.AddAsync(company);
       
    }

    public async Task DeleteAsync(Company company)
    {
        _context.Companies.Remove(company);
    }

    public async Task<List<Company>> GetAllAsync()
    {
        return await _context.Companies.ToListAsync();
    }

    public async Task<Company?> GetByIdAsync(int id)
    {
        return await _context.Companies.FindAsync(id);
    }

    public async Task<Company?> GetByNameAsync(string name)
    {
        return await _context.Companies.FirstOrDefaultAsync(c => c.Name == name);
    }

    public async Task UpdateAsync(Company company)
    {
        _context.Companies.Update(company);

    }
}