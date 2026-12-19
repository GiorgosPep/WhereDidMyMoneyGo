using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Model;

public class RoleCapability
{
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public int CapabilityId { get; set; }
    public Capability Capability { get; set; } = null!;
}