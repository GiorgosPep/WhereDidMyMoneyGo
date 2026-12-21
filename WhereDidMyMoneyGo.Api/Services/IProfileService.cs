using WhereDidMyMoneyGo.Api.Dtos;

namespace WhereDidMyMoneyGo.Api.Services;

public interface IProfileService
{
    Task<ProfileResponse> GetAsync(int userId, CancellationToken ct = default);
    Task<ProfileResponse> UpdateAsync(int userId, UpdateProfileRequest request, CancellationToken ct = default);
}