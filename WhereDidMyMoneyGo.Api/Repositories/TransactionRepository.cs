using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Data;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Repositories;

public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
{
    public TransactionRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Transaction>> GetForUserInRangeAsync(
        int userId, DateOnly from, DateOnly to, CancellationToken ct = default)
        => await DbSet.AsNoTracking()
                      .Include(t => t.Category)
                      .Where(t => t.UserId == userId && t.Date >= from && t.Date <= to)
                      .OrderByDescending(t => t.Date)
                      .ToListAsync(ct);
}