using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AuthLab.API.Data;
using AuthLab.API.Services;
using AuthLab.API.DTOs;
using AuthLab.API.Helpers;
using AuthLab.API.Models;
using BCrypt.Net;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;

    public AuthController(AppDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
       var user = await _context.Users
    .Include(u => u.Role)
    .FirstOrDefaultAsync(u => u.Email == request.Email);


        if (user == null)
            return Unauthorized("Invalid credentials");

        if (!BCrypt.Net.BCrypt.Verify(
            request.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials");

        var accessToken = _tokenService.CreateAccessToken(user);

        var refreshToken = _tokenService.CreateRefreshToken(user.Id);

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            accessToken,
            refreshToken = refreshToken.Token
        });
    }




    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (await _context.Users.AnyAsync(x => x.Email == request.Email))
            return BadRequest("User already exists");

var userRole = await _context.Role.FirstAsync(r => r.Name == "Admin");
        // 🔑 Use BCrypt directly
        var user = new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            , RoleId = userRole.Id  
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok("User registered successfully");
    }
  


[HttpPost("refresh")]
public async Task<IActionResult> Refresh(TokenRequest request)
{
    var existingToken = await _context.RefreshTokens
        .Include(rt => rt.User)
        .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

    if (existingToken == null ||
        existingToken.IsRevoked ||
        existingToken.ExpiresAt < DateTime.UtcNow)
    {
        return Unauthorized("Invalid refresh token");
    }

    // 🔒 Revoke old token
    existingToken.IsRevoked = true;

    // 🔁 Create new tokens
    var newAccessToken = _tokenService.CreateAccessToken(existingToken.User);
    var newRefreshToken = _tokenService.CreateRefreshToken(existingToken.UserId);

    _context.RefreshTokens.Add(newRefreshToken);
    await _context.SaveChangesAsync();

    return Ok(new
    {
        accessToken = newAccessToken,
        refreshToken = newRefreshToken.Token
    });
}

[HttpPost("logout")]
public async Task<IActionResult> Logout(TokenRequest request)
{
    var refreshToken = await _context.RefreshTokens
        .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

    if (refreshToken == null)
        return Ok(); // already logged out

    refreshToken.IsRevoked = true;
    refreshToken.RevokedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
    return Ok("Logged out");
}


}
