using System.Security.Claims;

namespace WhereDidMyMoneyGo.Api.Core.Security;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor) => _accessor = accessor;

    private ClaimsPrincipal? Principal => _accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public int? UserId
        => int.TryParse(Principal?.FindFirst(AppClaimTypes.UserId)?.Value, out var id)
            ? id
            : null;

    public string? Email => Principal?.FindFirst(AppClaimTypes.Email)?.Value;

    public string? Role => Principal?.FindFirst(AppClaimTypes.Role)?.Value;

    public IReadOnlyList<string> Capabilities
        => Principal?.FindAll(AppClaimTypes.Capability).Select(c => c.Value).ToList() ?? [];

    public bool HasCapability(string capability)
        => Principal?.HasClaim(AppClaimTypes.Capability, capability) ?? false;
}