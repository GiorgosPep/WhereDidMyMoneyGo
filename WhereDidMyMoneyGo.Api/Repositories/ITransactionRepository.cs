using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Repositories;

public interface ITransactionRepository : IBaseRepository<Transaction>
{
    Task<IReadOnlyList<Transaction>> GetForUserInRangeAsync(
        int userId, DateOnly from, DateOnly to, CancellationToken ct = default);
}