using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.Services;
using System.Security.Claims;

namespace ServiceFlow.Web.Controllers;

[Authorize] // Requires a valid JWT
[ApiController]
[Route("api/v1/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;

    public BookingsController(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet("my-bookings")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = GetUserId();
        var bookings = await _bookingService.GetCustomerBookingsAsync(userId);
        return Ok(bookings);
    }

    [HttpPost]
    [Authorize(Roles = "Customer")] // Only Customers can book
    public async Task<IActionResult> Create([FromBody] CreateBookingDto dto)
    {
        try
        {
            // Extract User ID from the JWT Claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("User ID not found in token.");

            if (!Guid.TryParse(userIdClaim, out Guid userId))
                return BadRequest("Invalid User ID format.");

            // Call the application service logic
            var bookingId = await _bookingService.CreateBookingAsync(userId, dto);

            return Ok(new
            {
                Message = "Booking confirmed and provider assigned!",
                BookingId = bookingId
            });
        }
        catch (Exception ex)
        {
            // This will catch our "No available providers" exception from the service
            return BadRequest(new { Message = ex.Message });
        }
    }

    // Helper method to extract Guid from JWT Claim
    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim!);
    }
}