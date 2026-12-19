using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Data;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Repositories;

public class RoleRepository : BaseRepository<Role>, IRoleRepository
{
    public RoleRepository(AppDbContext context) : base(context) { }

    public Task<Role?> GetByNameWithCapabilitiesAsync(string name, CancellationToken ct = default)
        => DbSet.Include(r => r.RoleCapabilities)
                   .ThenInclude(rc => rc.Capability)
                .FirstOrDefaultAsync(r => r.Name == name, ct);
}