using Microsoft.EntityFrameworkCore.Storage;
using WhereDidMyMoneyGo.Api.Data;
using WhereDidMyMoneyGo.Api.Repositories;

namespace WhereDidMyMoneyGo.Api.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IUserRepository Users { get; }
    public IRoleRepository Roles { get; }
    public ICategoryRepository Categories { get; }
    public ITransactionRepository Transactions { get; }
    public IBudgetRepository Budgets { get; }

    public UnitOfWork(
        AppDbContext context,
        IUserRepository users,
        IRoleRepository roles,
        ICategoryRepository categories,
        ITransactionRepository transactions,
        IBudgetRepository budgets)
    {
        _context = context;
        Users = users;
        Roles = roles;
        Categories = categories;
        Transactions = transactions;
        Budgets = budgets;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default)
        => _context.Database.BeginTransactionAsync(ct);
}