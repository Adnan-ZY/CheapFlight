using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Template.Infrastructure.Data;

namespace template.api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // <-- Ensures only logged-in users can access this
public class NotificationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public NotificationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/notifications
    [HttpGet]
    public async Task<IActionResult> GetMyNotifications()
    {
        // --- THIS IS THE CRITICAL FIX ---
        // 1. Get the User ID from the JWT token
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString))
        {
            return Unauthorized("User ID not found in token.");
        }

        if (!Guid.TryParse(userIdString, out var userId))
        {
            return BadRequest("Invalid User ID format.");
        }

        // 2. Query the database for notifications belonging ONLY to that user
        var notifications = await _context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
        // --- END OF FIX ---

        return Ok(notifications);
    }
}