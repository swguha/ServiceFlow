using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Interfaces;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Domain.Enums;
using ServiceFlow.Infrastructure.Persistence;

namespace ServiceFlow.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;

    public BookingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Booking>> GetAllByUserIdAsync(Guid userId)
    {
        // We use Include and ThenInclude to load the nested service data
        return await _context.Bookings
            .Include(b => b.Items)
                .ThenInclude(i => i.Service)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> IsSlotAvailableAsync(Guid serviceId, DateTime scheduledAt)
    {
        // Simple validation: Is there already a booking for this service at this exact time?
        // You can refine this logic later to check for overlapping durations.
        bool exists = await _context.BookingItems
            .AnyAsync(bi => bi.ServiceId == serviceId && bi.ScheduledAt == scheduledAt);

        return !exists;
    }

    public async Task AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        // Returns Task to satisfy the interface and allow 'await' in the Service layer
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Booking>> GetAllWithDetailsAsync()
    {
        return await _context.Bookings
            .Include(b => b.User) // Get Customer info
            .Include(b => b.Items)
                .ThenInclude(bi => bi.Service) // Get the actual Service name
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> UpdateStatusAsync(Guid id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return false;

        booking.Status =  BookingStatus.Confirmed;

        _context.Bookings.Update(booking);
        return await _context.SaveChangesAsync() > 0;
    }
}