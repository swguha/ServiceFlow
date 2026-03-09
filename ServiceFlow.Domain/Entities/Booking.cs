using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public string PaymentMethod { get; set; } = "CashOnDelivery";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int StateId { get; set; }

    // Navigation property for the multi-item checkout
    public ICollection<BookingItem> Items { get; set; } = new List<BookingItem>();
    public City City { get; set; }
    public State State { get; set; }
}