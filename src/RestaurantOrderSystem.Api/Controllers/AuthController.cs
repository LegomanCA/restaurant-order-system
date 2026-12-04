using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Api.Auth;
using RestaurantOrderSystem.Api.Contracts;
using RestaurantOrderSystem.Api.Data;
using AppUser = RestaurantOrderSystem.Api.Domain.User;

namespace RestaurantOrderSystem.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AppDbContext db, IPasswordHasher<AppUser> hasher, ITokenService tokens) : ControllerBase
{
    // POST /api/auth/login: anyone may call this
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);

        // Same message for "no such user" and "wrong password", so attackers can't discover which usernames exist
        if (user is null || !user.IsActive)
            return Unauthorized(new { message = "Invalid username or password." });

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Invalid username or password." });

        var (token, expires) = tokens.CreateToken(user);
        return new LoginResponse(token, expires, user.UserName, user.Role.ToString());
    }

    // GET /api/auth/me: any logged-in user; shows what the token says about you
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me() => Ok(new
    {
        userId = User.FindFirstValue("sub"),
        userName = User.Identity?.Name,
        role = User.FindFirstValue("role")
    });
}