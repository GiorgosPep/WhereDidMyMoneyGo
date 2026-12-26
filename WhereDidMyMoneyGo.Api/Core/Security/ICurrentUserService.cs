namespace WhereDidMyMoneyGo.Api.Core.Security;

/// <summary>
/// Αφαίρεση πάνω από το HttpContext. Έτσι τα services δεν χρειάζεται
/// να ξέρουν τίποτα για HTTP ή claims.
/// </summary>
public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    int? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    IReadOnlyList<string> Capabilities { get; }
    bool HasCapability(string capability);
}