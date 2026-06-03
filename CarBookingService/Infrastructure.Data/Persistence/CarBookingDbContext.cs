using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Persistence;

public class CarBookingDbContext : DbContext
{
    public DbSet<Client> Clients => Set<Client>();

    public DbSet<Manager> Managers => Set<Manager>();

    public DbSet<Car> Cars => Set<Car>();

    public DbSet<Booking> Bookings => Set<Booking>();

    public CarBookingDbContext(
        DbContextOptions<CarBookingDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CarBookingDbContext).Assembly);
    }
}