namespace WhereDidMyMoneyGo.Api.Dtos;

public record ProfileResponse(
    int Id,
    string Email,
    string FirstName,
    string LastName,
    string Role);

public record UpdateProfileRequest(
    string FirstName,
    string LastName);