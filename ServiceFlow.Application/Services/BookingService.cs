using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.Interfaces;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Application.Services;

public class BookingService
{
    private readonly IBookingRepository _bookingRepo;
    private readonly IServiceRepository _serviceRepo; // We need this to get prices
    private readonly IServiceProviderRepository _providerRepository;

    public BookingService(IBookingRepository bookingRepo, IServiceRepository serviceRepo, IServiceProviderRepository providerRepository)
    {
        _bookingRepo = bookingRepo;
        _serviceRepo = serviceRepo; 
        _providerRepository = providerRepository;
    }

    public async Task<IEnumerable<BookingResponseDto>> GetCustomerBookingsAsync(Guid userId)
    {
        // Repo should use .Include(b => b.Items).ThenInclude(i => i.Service)
        var bookings = await _bookingRepo.GetAllByUserIdAsync(userId);

        return bookings.Select(b => new BookingResponseDto
        {
            BookingId = b.Id,
            TotalAmount = b.TotalAmount,
            Status = b.Status.ToString(),
            CreatedAt = b.CreatedAt,
            Items = b.Items.Select(i => new BookingItemResponseDto
            {
                ServiceName = i.Service?.Name ?? "Unknown Service",
                ScheduledAt = i.ScheduledAt,
                Price = i.PriceAtBooking,
                ServiceProviderName = i.ProviderName ?? "Unassigned"
            }).ToList()
        });
    }

    public async Task<Guid> CreateBookingAsync(Guid userId, CreateBookingDto dto)
    {
        var booking = new Booking
        {
            UserId = userId,
            Phone = dto.Phone,
            Address = dto.Address,
            CityId = dto.CityId,      // Updated to int ID
            StateId = dto.StateId,    // Updated to int ID
            TotalAmount = dto.TotalAmount,
            PaymentMethod = dto.PaymentMethod,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            Items = new List<BookingItem>() // Ensure list is initialized
        };

        foreach (var itemDto in dto.Items)
        {
            // 1. Find a provider specific to THIS item's category and the booking's CityId
            var assignedProvider = await _providerRepository.GetAvailableProviderAsync(
                itemDto.CategoryId,
                dto.CityId,         // Use the validated ID
                itemDto.ScheduledAt,
                itemDto.TimeSlot
            );

            // 2. Fail-fast logic
            if (assignedProvider == null)
            {
                // Note: In a real enterprise app, you might want to return a specific 
                // Result object instead of throwing a generic Exception.
                throw new Exception($"Service Unavailable: We couldn't find an available professional for {itemDto.ServiceName} at the requested time.");
            }

            // 3. Create the individual item assignment
            var bookingItem = new BookingItem
            {
                ServiceId = itemDto.ServiceId,
                PriceAtBooking = itemDto.PriceAtBooking,
                ScheduledAt = itemDto.ScheduledAt,
                TimeSlot = itemDto.TimeSlot,
                ServiceProviderId = assignedProvider.ServiceProviderId, // Tied to the specific professional found
                ProviderName = assignedProvider.Name

            };

            booking.Items.Add(bookingItem);
        }

        // 4. Persistence
        await _bookingRepo.AddAsync(booking);

        // IMPORTANT: Ensure SaveChangesAsync() is called here or in the repo 
        // to finalize the transaction.

        return booking.Id;
    }

    public async Task<IEnumerable<AdminBookingDto>> GetAllBookingsForAdminAsync()
    {
        var bookings = await _bookingRepo.GetAllWithDetailsAsync();

        return bookings.Select(b => new AdminBookingDto
        {
            Id = b.Id,
            CustomerName = b.User?.Name ?? "Unknown",
            CustomerPhone = b.Phone,
            // Combine all service names from the BookingItems collection
            ServiceSummary = string.Join(", ", b.Items.Select(bi => bi.Service.Name)),
            TotalAmount = b.TotalAmount,
            Status = b.Status.ToString(),
            BookingDate = b.CreatedAt,
            Address = $"{b.Address}, {b.CityId}"
        });
    }

    public async Task<bool> ConfirmBookingAsync(Guid id)
    {
       
        return await _bookingRepo.UpdateStatusAsync(id);
    }
}
