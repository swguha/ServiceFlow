using Microsoft.EntityFrameworkCore;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    public DbSet<Category> Categories { get; set; }
    public DbSet<ServiceEntity> Services { get; set; }
    public DbSet<BookingItem> BookingItems { get; set; }
    public DbSet<ServiceProvider> ServiceProviders { get; set; }

    public DbSet<State> States { get; set; }
    public DbSet<City> Cities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Enabling Postgres xmin concurrency for both entities
        //modelBuilder.Entity<User>().UseXminAsConcurrencyToken();
       // modelBuilder.Entity<Booking>().UseXminAsConcurrencyToken();

        base.OnModelCreating(modelBuilder);
    }
}