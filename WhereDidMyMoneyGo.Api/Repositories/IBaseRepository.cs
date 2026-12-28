using System.Linq.Expressions;

namespace WhereDidMyMoneyGo.Api.Repositories;

public interface IBaseRepository<T> where T : class
{
    IQueryable<T> Query();
    IQueryable<T> QueryNoTracking();        // Για να αποφύγουμε την παρακολούθηση των οντοτήτων από το DbContext,
                                            // κάτι που μπορεί να βελτιώσει την απόδοση όταν δεν χρειάζεται να ενημερώσουμε τις οντότητες.

    Task<T?> GetByIdAsync(params object[] keyValues);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);

    Task AddAsync(T entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
}