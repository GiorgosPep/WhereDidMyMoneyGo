using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Repositories;

public interface ICategoryRepository : IBaseRepository<Category>
{
    // Προσωπικές + γενικές κατηγορίες που βλέπει ένας χρήστης
    Task<IReadOnlyList<Category>> GetAccessibleForUserAsync(int userId, CancellationToken ct = default);
}