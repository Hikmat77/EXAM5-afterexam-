using Application.DTOs;
using Application.DTOs.auth;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(AppDbContext db, TokenService tokenService) : ControllerBase
{
    private readonly AppDbContext _db = db;
    private readonly TokenService _tokenService = tokenService;
    private readonly PasswordHasher<AppUser> _hasher = new();

    // POST /auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Username and Password are required" });

        var exists = await _db.AppUsers.AnyAsync(u => u.Username == request.Username);
        if (exists)
            return Conflict(new { message = "User already exists" });

        var user = new AppUser { Username = request.Username };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.AppUsers.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Registered successfully" });
    }

    // POST /auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Username and Password are required" });

        var user = await _db.AppUsers.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user is null)
            return Unauthorized(new { message = "Wrong username or password" });

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Wrong username or password" });

        var token = _tokenService.CreateToken(user);
        return Ok(new AuthResponse() { Token = token });
    }

    // POST /auth/logout
    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logged out. Delete the token on the client." });
    }
}