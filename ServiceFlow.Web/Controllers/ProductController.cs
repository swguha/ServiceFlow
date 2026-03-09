using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Application.Services;

namespace ServiceFlow.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController(IProductService serviceService) : ControllerBase
{
    [HttpGet("offers")]
    [AllowAnonymous]
    public async Task<IActionResult> GetSpecialOffers()
        => Ok(await serviceService.GetSpecialOffers());

    [HttpGet]
    [AllowAnonymous]
    //public async Task<IActionResult> GetAllServices([FromQuery] int page = 1, [FromQuery] string? category = null)
    //    => Ok(await serviceService.GetAllServices(page, 10, category));

 
    public async Task<IActionResult> GetAllServices([FromQuery] string? category = null)
    {
        // We no longer pass 'page' or 'pageSize' to the service layer.
        var services = await serviceService.GetAllServices(category);
        return Ok(services);
    }
}