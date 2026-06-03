using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Persistence.Repositories;

public class ManagerRepository : IManagerRepository
{
    private readonly CarBookingDbContext _context;

    public ManagerRepository(CarBookingDbContext context)
    {
        _context = context;
    }

    public async Task<Manager?> GetByIdAsync(Guid id)
    {
        return await _context.Managers
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IEnumerable<Manager>> GetAllAsync()
    {
        return await _context.Managers.ToListAsync();
    }

    public async Task AddAsync(Manager manager)
    {
        await _context.Managers.AddAsync(manager);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Manager manager)
    {
        _context.Managers.Update(manager);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var manager = await GetByIdAsync(id);

        if (manager is null)
            return;

        _context.Managers.Remove(manager);
        await _context.SaveChangesAsync();
    }
}