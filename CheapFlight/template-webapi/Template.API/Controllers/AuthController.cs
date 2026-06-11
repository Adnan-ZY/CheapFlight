using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Template.Application.DTOs;
using Template.Application.Interfaces;
using Template.Core.Entities;
using Template.Infrastructure.Data;

namespace Template.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public AuthController(ApplicationDbContext context, IPasswordService passwordService, ITokenService tokenService)
    {
        _context = context;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            return BadRequest("An account with this email already exists.");
        }

        var hashedPassword = _passwordService.HashPassword(request.Password);
        var user = new User { Email = request.Email, HashedPassword = hashedPassword };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = $"User {user.Email} registered successfully!" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null || !_passwordService.VerifyPassword(user.HashedPassword, request.Password))
        {
            return Unauthorized("Invalid email or password.");
        }

        var token = _tokenService.CreateToken(user);

        return Ok(new AuthResponse
        {
            Email = user.Email,
            Token = token
        });
    }

    // --- NEW PROTECTED ENDPOINT ---
    [HttpGet("me")]
    [Authorize] // This attribute ensures only authenticated users can access this.
    public async Task<IActionResult> GetCurrentUser()
    {
        // The [Authorize] attribute validates the token.
        // We can then safely get the user's ID from the token's "claims".
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdString, out var userId))
        {
            // This should not happen if the token is valid, but it's good practice to check.
            return Unauthorized();
        }

        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            return NotFound("User not found.");
        }

        // Return a safe object without the password hash.
        return Ok(new { user.Id, user.Email, user.CreatedAt });
    }
}