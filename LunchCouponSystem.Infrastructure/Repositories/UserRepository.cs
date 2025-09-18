
using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Enums;
using LunchCouponSystem.Domain.Interfaces.Repositories;
using LunchCouponSystem.Infrastructure;

using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LunchCouponSystem.Infrastructure.Repositories;


public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User> GetByIdAsync(int id)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<User>> GetUsersByRoleAsync(Role role)
    {
        return await _context.Users
            .Where(u => u.Role == role)
            .ToListAsync();
    }


    public async Task CreateUserAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task<User> LoginAsync(string email, string password)
    {

        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == password);
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(User user)
    {
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<User>> FindAsync(Expression<Func<User, bool>> predicate)
    {
        return await _context.Users
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<bool> IsEmailUniqueAsync(string email)
    {
        return !await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<User?> GetAdminUserAsync()
    {
        return await _context.Users
         .AsNoTracking()
         .FirstOrDefaultAsync(u => u.Role == Role.Admin && (u.IsDeleted == false || u.IsDeleted == null));

    }

    public async Task<List<User>> GetEmployeesByCompanyIdAsync(int companyId)
    {
        return await _context.Users
            .Where(u => u.CompanyId == companyId)
            .ToListAsync();
    }

    public async Task<User> GetUserByUserNameAsync(string username)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
    }

    public async Task AddAsync(User user)
    {
        await _context.Set<User>().AddAsync(user);
    }

    public async Task<User> GetByConfirmTokenAsync(string token)
    {
        return await _context.Users
            .FirstOrDefaultAsync(x => x.ConfirmToken == token);
    }

    public async Task<User> GetUserByResetTokenAsync(string token)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.PasswordResetToken == token);
    }

    public async Task<List<User>> GetCashiersCreatedByAsync(int companyId)
    {
        var result = await (
            from cashier in _context.Users
            join creator in _context.Users
                on cashier.CreatedBy equals creator.Id
            where cashier.Role == Role.Cashier && creator.CompanyId == companyId
            select cashier
        ).ToListAsync();

        return result;
    }

}

