using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Api.Contracts;
using RestaurantOrderSystem.Api.Data;
using AppUser = RestaurantOrderSystem.Api.Domain.User;

namespace RestaurantOrderSystem.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]   // every endpoint in this controller is for admins only
public class UsersController(AppDbContext db, IPasswordHasher<AppUser> hasher) : ControllerBase
{
    // GET /api/users: list all staff accounts
    [HttpGet]
    public async Task<ActionResult<List<UserResponse>>> GetAll() =>
        await db.Users
            .OrderBy(u => u.UserName)
            .Select(u => new UserResponse(u.Id, u.UserName, u.Role.ToString(), u.IsActive))
            .ToListAsync();

    // POST /api/users: create a waiter, cook, cashier or another admin
    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(CreateUserRequest request)
    {
        if (await db.Users.AnyAsync(u => u.UserName == request.UserName))
            return Conflict(new { message = "Username already exists." });

        var user = new AppUser { UserName = request.UserName, Role = request.Role };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var response = new UserResponse(user.Id, user.UserName, user.Role.ToString(), user.IsActive);
        return Created($"/api/users/{user.Id}", response);
    }
}