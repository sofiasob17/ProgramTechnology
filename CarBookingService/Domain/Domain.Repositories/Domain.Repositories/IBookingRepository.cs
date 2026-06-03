using Domain.Entities;

namespace Domain.Repositories;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(Guid id);

    Task<IEnumerable<Booking>> GetAllAsync();

    Task AddAsync(Booking booking);

    Task UpdateAsync(Booking booking);

    Task DeleteAsync(Guid id);
}