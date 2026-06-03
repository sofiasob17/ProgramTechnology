using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Persistence.Repositories;

public class CarRepository : ICarRepository
{
    private readonly CarBookingDbContext _context;

    public CarRepository(CarBookingDbContext context)
    {
        _context = context;
    }

    public async Task<Car?> GetByIdAsync(Guid id)
    {
        return await _context.Cars
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IEnumerable<Car>> GetAllAsync()
    {
        return await _context.Cars.ToListAsync();
    }

    public async Task AddAsync(Car car)
    {
        await _context.Cars.AddAsync(car);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Car car)
    {
        _context.Cars.Update(car);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var car = await GetByIdAsync(id);

        if (car is null)
            return;

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();
    }
}