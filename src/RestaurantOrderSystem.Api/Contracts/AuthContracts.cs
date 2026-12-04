using System.ComponentModel.DataAnnotations;
using RestaurantOrderSystem.Api.Domain;

namespace RestaurantOrderSystem.Api.Contracts;

// What the client sends and receives (kept separate from database entities on purpose)
public record LoginRequest(
    [Required] string UserName,
    [Required] string Password);

public record LoginResponse(string Token, DateTime ExpiresAtUtc, string UserName, string Role);

public record CreateUserRequest(
    [Required, StringLength(50, MinimumLength = 3)] string UserName,
    [Required, StringLength(100, MinimumLength = 8)] string Password,
    [EnumDataType(typeof(UserRole))] UserRole Role);

public record UserResponse(int Id, string UserName, string Role, bool IsActive);