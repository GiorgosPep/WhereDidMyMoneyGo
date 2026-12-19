using Microsoft.EntityFrameworkCore.Storage;
using WhereDidMyMoneyGo.Api.Data;
using WhereDidMyMoneyGo.Api.Repositories;

namespace WhereDidMyMoneyGo.Api.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private bool _disposed;

    private IUserRepository? _users;
    private IRoleRepository? _roles;
    private ICategoryRepository? _categories;
    private ITransactionRepository? _transactions;
    private IBudgetRepository? _budgets;

    public UnitOfWork(AppDbContext context) => _context = context;

    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IRoleRepository Roles => _roles ??= new RoleRepository(_context);
    public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);
    public ITransactionRepository Transactions => _transactions ??= new TransactionRepository(_context);
    public IBudgetRepository Budgets => _budgets ??= new BudgetRepository(_context);

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default)
        => _context.Database.BeginTransactionAsync(ct);

    public void Dispose()
    {
        if (_disposed) return;
        _context.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        await _context.DisposeAsync();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}