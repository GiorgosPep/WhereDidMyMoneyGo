namespace WhereDidMyMoneyGo.Api.Dtos;

public record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Role = null);

public record LoginRequest(
    string Email,
    string Password);

public record AuthResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    AuthenticatedUser User);

public record AuthenticatedUser(
    int Id,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    IReadOnlyList<string> Capabilities);