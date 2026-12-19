using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Model;

public class Role : BaseEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<RoleCapability> RoleCapabilities { get; set; } = new List<RoleCapability>();
}