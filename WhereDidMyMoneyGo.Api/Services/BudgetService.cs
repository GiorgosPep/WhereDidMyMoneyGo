using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class BudgetService : IBudgetService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<BudgetService> _logger;

    public BudgetService(IUnitOfWork uow, ILogger<BudgetService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<IReadOnlyList<BudgetResponse>> GetForUserAndMonthAsync(int userId, int year, int month, CancellationToken ct = default)
    {
        ValidateYearMonth(year, month);
        var budgets = await _uow.Budgets.GetForUserAndMonthAsync(userId, year, month, ct);
        return budgets.Select(b => Map(b, b.Category)).ToList();
    }

    public async Task<BudgetResponse> GetByIdAsync(int userId, int budgetId, CancellationToken ct = default)
    {
        var budget = await LoadOwnedOrThrowAsync(userId, budgetId, ct);
        return Map(budget, budget.Category);
    }

    public async Task<BudgetResponse> CreateAsync(int userId, CreateBudgetRequest request, CancellationToken ct = default)
    {
        ValidateYearMonth(request.Year, request.Month);
        ValidateAmount(request.Amount);

        Category? category = null;

        if (request.CategoryId.HasValue)
        {
            category = await ResolveExpenseCategoryAsync(userId, request.CategoryId.Value, ct);
        }

        bool duplicateExists = await DuplicateExistsAsync(userId, request.Year, request.Month, request.CategoryId, ct);

        if (duplicateExists)
        {
            throw new ConflictException("A budget already exists for this period.");
        }

        Budget budget = new Budget();
        budget.UserId = userId;
        budget.Year = request.Year;
        budget.Month = request.Month;
        budget.Amount = request.Amount;
        budget.CategoryId = request.CategoryId;

        await _uow.Budgets.AddAsync(budget, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Budget {BudgetId} created for user {UserId}", budget.Id, userId);

        return Map(budget, category);
    }

    public async Task<BudgetResponse> UpdateAsync(int userId, int budgetId, UpdateBudgetRequest request, CancellationToken ct = default)
    {
        ValidateAmount(request.Amount);

        var budget = await LoadOwnedOrThrowAsync(userId, budgetId, ct);
        budget.Amount = request.Amount;

        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Budget {BudgetId} updated for user {UserId}", budgetId, userId);

        return Map(budget, budget.Category);
    }

    public async Task DeleteAsync(int userId, int budgetId, CancellationToken ct = default)
    {
        var budget = await LoadOwnedOrThrowAsync(userId, budgetId, ct);

        _uow.Budgets.Remove(budget);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Budget {BudgetId} deleted for user {UserId}", budgetId, userId);
    }

    private async Task<bool> DuplicateExistsAsync(int userId, int year, int month, int? categoryId, CancellationToken ct)
    {
        var query = _uow.Budgets.Query().Where(b => b.UserId == userId && b.Year == year && b.Month == month);

        if (categoryId.HasValue)
        {
            int id = categoryId.Value;
            query = query.Where(b => b.CategoryId == id);
        }
        else
        {
            query = query.Where(b => b.CategoryId == null);
        }

        return await query.AnyAsync(ct);
    }

    private async Task<Budget> LoadOwnedOrThrowAsync(int userId, int budgetId, CancellationToken ct)
    {
        var budget = await _uow.Budgets.Query().Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == budgetId, ct);

        if (budget == null)
        {
            throw new NotFoundException("Budget", budgetId);
        }

        if (budget.UserId != userId)
        {
            throw new ForbiddenException();
        }

        return budget;
    }

    private async Task<Category> ResolveExpenseCategoryAsync(int userId, int categoryId, CancellationToken ct)
    {
        var category = await _uow.Categories.FirstOrDefaultAsync(c => c.Id == categoryId, ct);

        if (category == null)
        {
            throw new ValidationException("CategoryId", "Category not found.");
        }

        if (category.UserId != null && category.UserId != userId)
        {
            throw new ForbiddenException("Category does not belong to the user.");
        }

        if (category.Type != TransactionType.Expense)
        {
            throw new ValidationException("CategoryId", "Budget category must be an expense category.");
        }

        return category;
    }

    private static void ValidateYearMonth(int year, int month)
    {
        if (month < 1 || month > 12)
        {
            throw new ValidationException("Month", "Month must be between 1 and 12.");
        }

        if (year < 2000 || year > 2100)
        {
            throw new ValidationException("Year", "Invalid year.");
        }
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ValidationException("Amount", "Amount must be greater than zero.");
        }
    }

    private static BudgetResponse Map(Budget budget, Category? category)
    {
        string? categoryName = null;

        if (category != null)
        {
            categoryName = category.Name;
        }

        return new BudgetResponse(budget.Id, budget.Year, budget.Month, budget.Amount, budget.CategoryId, categoryName);
    }
}