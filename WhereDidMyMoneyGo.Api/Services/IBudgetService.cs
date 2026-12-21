using WhereDidMyMoneyGo.Api.Dtos;

namespace WhereDidMyMoneyGo.Api.Services;

public interface IBudgetService
{
    Task<IReadOnlyList<BudgetResponse>> GetForUserAndMonthAsync(
        int userId, int year, int month, CancellationToken ct = default);
    Task<BudgetResponse> GetByIdAsync(int userId, int budgetId, CancellationToken ct = default);
    Task<BudgetResponse> CreateAsync(int userId, CreateBudgetRequest request, CancellationToken ct = default);
    Task<BudgetResponse> UpdateAsync(int userId, int budgetId, UpdateBudgetRequest request, CancellationToken ct = default);
    Task DeleteAsync(int userId, int budgetId, CancellationToken ct = default);
}