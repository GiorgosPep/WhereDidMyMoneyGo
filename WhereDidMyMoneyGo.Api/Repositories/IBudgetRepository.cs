using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Repositories;

public interface IBudgetRepository : IBaseRepository<Budget>
{
    Task<IReadOnlyList<Budget>> GetForUserAndMonthAsync(
        int userId, int year, int month, CancellationToken ct = default);
}