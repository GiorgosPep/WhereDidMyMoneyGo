using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByEmailWithRoleAndCapabilitiesAsync(string email, CancellationToken ct = default);
    Task<User?> GetByIdWithRoleAndCapabilitiesAsync(int id, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
}