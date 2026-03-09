namespace ServiceFlow.Application.DTOs;

public class BookingRequestDto
{
    public List<CartItemDto> Items { get; set; } = new();
    public string PaymentMethod { get; set; } = "CashOnDelivery";
}

public class CartItemDto
{
    public Guid ServiceId { get; set; }
    public DateTime ScheduledAt { get; set; }
}

public class BookingResponseDto
{
    public Guid BookingId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<BookingItemResponseDto> Items { get; set; } = new();
}

public class BookingItemResponseDto
{
    public string ServiceName { get; set; }
    public DateTime ScheduledAt { get; set; }
    public decimal Price { get; set; }
    public string ServiceProviderName { get; set; }
}

public class CreateBookingDto
{
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CityId { get; set; }   // Foreign Key to City table
    public int StateId { get; set; }  // Foreign Key to State table
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = "Cash";

    public List<CreateBookingItemDto> Items { get; set; } = new();
}

public class CreateBookingItemDto
{
    public Guid ServiceId { get; set; }
    public Guid CategoryId { get; set; } // Needed to find the right provider
    public decimal PriceAtBooking { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string TimeSlot { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
}