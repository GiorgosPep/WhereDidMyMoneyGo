using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Data;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Repositories;

public class BudgetRepository : BaseRepository<Budget>, IBudgetRepository
{
    public BudgetRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Budget>> GetForUserAndMonthAsync(
        int userId, int year, int month, CancellationToken ct = default)
        => await DbSet.AsNoTracking()
                      .Include(b => b.Category)
                      .Where(b => b.UserId == userId && b.Year == year && b.Month == month)
                      .ToListAsync(ct);
}