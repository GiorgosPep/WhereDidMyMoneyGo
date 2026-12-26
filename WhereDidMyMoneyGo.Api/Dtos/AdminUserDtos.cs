namespace WhereDidMyMoneyGo.Api.Dtos;

public record AdminUserResponse(
    int Id,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    bool IsActive,
    DateTime Created);

public record CreateUserRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string Role);

public record UpdateUserRoleRequest(string Role);

public record UpdateUserStatusRequest(bool IsActive);

public record RoleResponse(int Id, string Name);