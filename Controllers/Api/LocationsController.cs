using Microsoft.AspNetCore.Mvc;
using OBilet.Models.Obilet;
using OBilet.Services;

namespace OBilet.Controllers.Api;

[ApiController]
[Route("api/locations")]
public class LocationsController : ControllerBase
{
    private readonly ObiletSessionProvider _sessionProvider;
    private readonly ObiletClient _obiletClient;

    public LocationsController(ObiletSessionProvider sessionProvider, ObiletClient obiletClient)
    {
        _sessionProvider = sessionProvider;
        _obiletClient = obiletClient;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? search)
    {
        ApiResponse<List<LocationDto>>? response;
        try
        {
            response = await _sessionProvider.ExecuteWithSessionAsync(
                HttpContext,
                session => _obiletClient.GetBusLocationsAsync(session, search));
        }
        catch
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { message = "Konumlar alınamadı." });
        }

        if (response?.Data == null)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { message = "Konumlar alınamadı." });
        }

        return Ok(response.Data);
    }
}
