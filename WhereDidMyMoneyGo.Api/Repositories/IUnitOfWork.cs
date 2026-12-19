using Microsoft.EntityFrameworkCore.Storage;
using WhereDidMyMoneyGo.Api.Repositories;

namespace WhereDidMyMoneyGo.Api.UnitOfWork;

public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
    IUserRepository Users { get; }
    IRoleRepository Roles { get; }
    ICategoryRepository Categories { get; }
    ITransactionRepository Transactions { get; }
    IBudgetRepository Budgets { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default);
}