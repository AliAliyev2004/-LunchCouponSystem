using LunchCouponSystem.Application.Security;
using LunchCouponSystem.Domain.Interfaces;
using LunchCouponSystem.Domain.Interfaces.Repositories;
using LunchCouponSystem.Infrastructure;
using LunchCouponSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace LunchCouponSystem.DAL.MySql.UnitOfWork.MySqlUnitOfWork;

public class UnitOfWork : IUnitOfWork, IAsyncDisposable
{
    private readonly AppDbContext _context;
    private readonly IUserContext _userContext;
    private IDbContextTransaction _transaction;

    public UnitOfWork(AppDbContext context, IUserContext userContext)
    {
        _context = context;
        _userContext = userContext;
    }

    // Repository fields
    private UserRepository _userRepository;
    private CouponRepository _couponRepository;
    private RefreshTokenRepository _refreshTokenRepository;
    private CompanyRepository _companyRepository;
    private RestaurantRepository _restaurantRepository;
    private CouponRedemptionRepository _couponRedemptionRepository;


    // Repository properties
    public IUserRepository Users => _userRepository ??= new UserRepository(_context);
    public ICouponRepository Coupons => _couponRepository ??= new CouponRepository(_context);
    public IRefreshTokenRepository RefreshTokens => _refreshTokenRepository ??= new RefreshTokenRepository(_context);
    public ICompanyRepository Companies => _companyRepository ??= new CompanyRepository(_context);
    public IRestaurantRepository Restaurants => _restaurantRepository ??= new RestaurantRepository(_context);
    public ICouponRedemptionRepository CouponRedemptions => _couponRedemptionRepository ??= new CouponRedemptionRepository(_context, _userContext);




    // Transaction
    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        if (_transaction != null)
            return _transaction;

        _transaction = await _context.Database.BeginTransactionAsync();
        return _transaction;
    }

    public async Task CommitAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
                await _transaction.CommitAsync();
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }


    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        await _context.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    
}
