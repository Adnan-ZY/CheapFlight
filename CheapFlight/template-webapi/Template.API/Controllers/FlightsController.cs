using Microsoft.AspNetCore.Mvc;
using Template.Application.DTOs;
using Template.Application.Interfaces;

namespace Template.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController : ControllerBase
{
    private readonly IFlightSearchService _flightSearchService;

    public FlightsController(IFlightSearchService flightSearchService)
    {
        _flightSearchService = flightSearchService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] FlightSearchRequest request)
    {
        // Simple validation
        if (string.IsNullOrEmpty(request.Origin) || string.IsNullOrEmpty(request.Destination))
        {
            return BadRequest("Origin and Destination are required. (e.g., JFK and LHR)");
        }

        var results = await _flightSearchService.SearchFlightsAsync(request);

        return Ok(new
        {
            TotalResults = results.Count(),
            Data = results
        });
    }
}