namespace ServiceFlow.Domain.Entities;

public class BookingItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    public Guid ServiceId { get; set; }
    public ServiceEntity Service { get; set; } = null!;
    public decimal PriceAtBooking { get; set; }
    public DateTime ScheduledAt { get; set; }

    // Add these for the Scheduler & Load Balancer
    public string TimeSlot { get; set; } = string.Empty; // e.g., "Morning", "Afternoon"
    public Guid? ServiceProviderId { get; set; } // Nullable, dynamically assigned
    public Guid CategoryId { get; set; } // Needed to know what type of provider to assign
    public string ProviderName { get; set; } 
}