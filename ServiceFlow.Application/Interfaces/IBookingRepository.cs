using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Application.Interfaces;

public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetAllByUserIdAsync(Guid userId);
    Task<IEnumerable<Booking>> GetAllWithDetailsAsync();
    Task<bool> IsSlotAvailableAsync(Guid serviceId, DateTime scheduledAt);
    Task AddAsync(Booking booking);
    Task SaveChangesAsync();
    Task<bool> UpdateStatusAsync(Guid id);

}