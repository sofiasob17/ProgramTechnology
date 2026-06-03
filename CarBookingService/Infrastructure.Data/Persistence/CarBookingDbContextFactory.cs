using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Data.Persistence;

public class CarBookingDbContextFactory
    : IDesignTimeDbContextFactory<CarBookingDbContext>
{
    public CarBookingDbContext CreateDbContext(string[] args)
    {
        var options =
            new DbContextOptionsBuilder<CarBookingDbContext>()
                .UseSqlServer(
                    @"Server=(localdb)\MSSQLLocalDB;
                      Database=CarBookingDb;
                      Trusted_Connection=True;
                      TrustServerCertificate=True")
                .Options;

        return new CarBookingDbContext(options);
    }
}