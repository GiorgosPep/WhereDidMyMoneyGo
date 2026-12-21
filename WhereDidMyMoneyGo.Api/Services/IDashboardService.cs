using WhereDidMyMoneyGo.Api.Dtos;

namespace WhereDidMyMoneyGo.Api.Services;

public interface IDashboardService
{
    Task<DashboardResponse> GetAsync(int userId, int year, int month, CancellationToken ct = default);
}