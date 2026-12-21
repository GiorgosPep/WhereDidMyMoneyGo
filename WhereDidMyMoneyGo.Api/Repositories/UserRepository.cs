using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Data;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => DbSet.Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> GetByEmailWithRoleAndCapabilitiesAsync(string email, CancellationToken ct = default)
        => DbSet.Include(u => u.Role)
                    .ThenInclude(r => r.RoleCapabilities)
                        .ThenInclude(rc => rc.Capability)
                .FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> GetByIdWithRoleAndCapabilitiesAsync(int id, CancellationToken ct = default)
        => DbSet.Include(u => u.Role)
                    .ThenInclude(r => r.RoleCapabilities)
                        .ThenInclude(rc => rc.Capability)
                .FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => DbSet.AnyAsync(u => u.Email == email, ct);
}