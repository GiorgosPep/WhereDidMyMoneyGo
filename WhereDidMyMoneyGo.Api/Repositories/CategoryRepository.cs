using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Data;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Repositories;

public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Category>> GetAccessibleForUserAsync(int userId, CancellationToken ct = default)
        => await DbSet.AsNoTracking()
                      .Where(c => c.UserId == userId || c.UserId == null)
                      .ToListAsync(ct);
}