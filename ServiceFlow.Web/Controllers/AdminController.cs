using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.Services;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{

    private readonly BookingService _bookingService;
    private readonly IProductService _adminService;

    public AdminController(IProductService adminService, BookingService bookingService)
    {
        _adminService = adminService;
   
        _bookingService = bookingService;
    }

    [HttpPatch("services/{id}")]
    public async Task<IActionResult> UpdateService(Guid id, [FromBody] ServiceUpdateDto dto)
    {
        var success = await _adminService.UpdateServiceAsync(id, dto);
        return success ? Ok(new { message = "Update Successful" }) : NotFound();
    }

    [HttpGet("bookings/all")]
    public async Task<IActionResult> GetBookings()
    {
        var result = await _bookingService.GetAllBookingsForAdminAsync();
        return Ok(result);
    }

    [HttpPatch("bookings/{id}/confirm")]
    public async Task<IActionResult> ConfirmBooking(Guid id)
    {
        var success = await _bookingService.ConfirmBookingAsync(id);
        return success ? Ok(new { message = "Booking Confirmed" }) : BadRequest();
    }
}