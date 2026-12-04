namespace RestaurantOrderSystem.Api.Auth;

// Strongly-typed version of the "Jwt" section in the configuration
public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;        // secret used to sign tokens (from user-secrets)
    public string Issuer { get; set; } = string.Empty;     // who created the token
    public string Audience { get; set; } = string.Empty;   // who the token is meant for
    public int ExpiryMinutes { get; set; } = 60;           // how long a token stays valid
}