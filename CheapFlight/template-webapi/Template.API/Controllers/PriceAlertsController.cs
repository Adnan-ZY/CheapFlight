using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Template.Application.DTOs;
using Template.Core.Entities;
using Template.Infrastructure.Data;

namespace Template.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // IMPORTANT: All actions in this controller require authentication
public class PriceAlertsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PriceAlertsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/pricealerts
    // Gets all alerts for the currently logged-in user
    [HttpGet]
    public async Task<IActionResult> GetUserAlerts()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var alerts = await _context.PriceAlerts
            .Where(pa => pa.UserId == userId)
            .AsNoTracking()
            .ToListAsync();

        return Ok(alerts);
    }

    // POST: api/pricealerts
    // Creates a new alert for the currently logged-in user
    [HttpPost]
    public async Task<IActionResult> CreateAlert([FromBody] CreateAlertRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var alert = new PriceAlert
        {
            UserId = userId.Value,
            Origin = request.Origin,
            Destination = request.Destination,
            PriceThreshold = request.PriceThreshold,
            DepartureDate = request.DepartureDate
        };

        await _context.PriceAlerts.AddAsync(alert);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUserAlerts), new { id = alert.Id }, alert);
    }

    // DELETE: api/pricealerts/5
    // Deletes a specific alert owned by the currently logged-in user
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAlert(Guid id)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var alert = await _context.PriceAlerts
            .FirstOrDefaultAsync(pa => pa.Id == id && pa.UserId == userId);

        if (alert == null)
        {
            // Return NotFound even if the alert exists but belongs to another user.
            // This prevents leaking information.
            return NotFound();
        }

        _context.PriceAlerts.Remove(alert);
        await _context.SaveChangesAsync();

        return NoContent(); // Standard response for a successful DELETE
    }

    // Helper method to get the user ID from the token
    private Guid? GetCurrentUserId()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userIdString, out var userId))
        {
            return userId;
        }
        return null;
    }
}