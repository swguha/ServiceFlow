using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Dtos;
using ServiceFlow.Services;

[ApiController]
[Route("api/v1/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly LocationService _locationService;

    public LocationsController(LocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StateResponseDto>>> GetLocations()
    {
        var locations = await _locationService.GetOperatingLocationsAsync();
        return Ok(locations);
    }
}