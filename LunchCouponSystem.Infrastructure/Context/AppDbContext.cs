using LunchCouponSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LunchCouponSystem.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
        

    }
    public DbSet<User> Users { get; set; }
    public DbSet<Coupon> Coupons { get; set; }

    public DbSet<Company> Companies { get; set; }
    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<CouponRedemption> CouponRedemptions { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<CouponRestaurant> CouponRestaurants { get; set; }
    public DbSet<RestaurantCompany> RestaurantCompany { get; set; } 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
   

        modelBuilder.Entity<User>()
             .HasOne(u => u.Restaurant)  
             .WithOne(r => r.User)       
             .HasForeignKey<User>(u => u.RestaurantId)  
             .OnDelete(DeleteBehavior.Restrict); 

        modelBuilder.Entity<Restaurant>()
            .HasOne(r => r.User)         
            .WithOne(u => u.Restaurant)   
            .HasForeignKey<Restaurant>(r => r.UserId) 
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CouponRedemption>()
            .HasOne(cr => cr.Cashier)
            .WithMany()
            .HasForeignKey(cr => cr.CashierId)
            .OnDelete(DeleteBehavior.Restrict);

  



    }



}