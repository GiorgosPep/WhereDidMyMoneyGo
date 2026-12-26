using WhereDidMyMoneyGo.Api.Dtos;

namespace WhereDidMyMoneyGo.Api.Services;

public interface IUserAdminService
{
    Task<IReadOnlyList<AdminUserResponse>> GetAllAsync(CancellationToken ct = default);
    Task<AdminUserResponse> GetByIdAsync(int userId, CancellationToken ct = default);
    Task<AdminUserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<AdminUserResponse> UpdateRoleAsync(int userId, string roleName, int actingAdminId, CancellationToken ct = default);
    Task<AdminUserResponse> SetActiveAsync(int userId, bool isActive, int actingAdminId, CancellationToken ct = default);
    Task DeleteAsync(int userId, int actingAdminId, CancellationToken ct = default);
    Task<IReadOnlyList<RoleResponse>> GetRolesAsync(CancellationToken ct = default);
}