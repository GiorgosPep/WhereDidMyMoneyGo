using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Services;

public interface IStatisticsService
{
    Task<CategoryBreakdownResponse> GetCategoryBreakdownAsync(
        int userId, int year, int month, TransactionType type, CancellationToken ct = default);

    Task<MonthlyTrendResponse> GetMonthlyTrendAsync(
        int userId, int year, CancellationToken ct = default);
}