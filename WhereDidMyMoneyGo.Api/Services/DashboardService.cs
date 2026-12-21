using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class DashboardService : IDashboardService
{
    private const int RecentTransactionCount = 5;

    private readonly IUnitOfWork _uow;
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(IUnitOfWork uow, ILogger<DashboardService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<DashboardResponse> GetAsync(int userId, int year, int month, CancellationToken ct = default)
    {
        ValidateYearMonth(year, month);

        DateOnly from = new DateOnly(year, month, 1);
        DateOnly to = from.AddMonths(1).AddDays(-1);

        DateOnly previousFrom = from.AddMonths(-1);

        MonthTotals current = await GetMonthTotalsAsync(userId, from, to, ct);
        MonthTotals previous = await GetMonthTotalsAsync(userId, previousFrom, from.AddDays(-1), ct);

        MonthComparison comparison = BuildComparison(current, previous);

        IReadOnlyList<BudgetProgress> budgets = await BuildBudgetProgressAsync(userId, year, month, from, to, current.Expenses, ct);
        IReadOnlyList<TransactionResponse> recent = await GetRecentTransactionsAsync(userId, ct);

        _logger.LogInformation("Dashboard built for user {UserId}, {Year}-{Month}", userId, year, month);

        return new DashboardResponse(
            year,
            month,
            current.Income,
            current.Expenses,
            current.Income - current.Expenses,
            comparison,
            budgets,
            recent);
    }

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------

    private async Task<MonthTotals> GetMonthTotalsAsync(int userId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        var rows = await _uow.Transactions.Query()
            .AsNoTracking()
            .Where(t => t.UserId == userId && t.Date >= from && t.Date <= to)
            .Select(t => new { t.Amount, CategoryType = t.Category.Type })
            .ToListAsync(ct);

        decimal income = rows.Where(r => r.CategoryType == TransactionType.Income).Sum(r => r.Amount);
        decimal expenses = rows.Where(r => r.CategoryType == TransactionType.Expense).Sum(r => r.Amount);

        return new MonthTotals(income, expenses);
    }

    private static MonthComparison BuildComparison(MonthTotals current, MonthTotals previous)
    {
        return new MonthComparison(
            previous.Income,
            previous.Expenses,
            current.Income - previous.Income,
            current.Expenses - previous.Expenses,
            PercentChange(previous.Income, current.Income),
            PercentChange(previous.Expenses, current.Expenses));
    }

    /// <summary>
    /// Returns null when the previous value is zero, because the change
    /// as a percentage is undefined in that case.
    /// </summary>
    private static decimal? PercentChange(decimal previous, decimal current)
    {
        if (previous == 0)
        {
            return null;
        }

        return Math.Round((current - previous) / previous * 100m, 2);
    }

    private async Task<IReadOnlyList<BudgetProgress>> BuildBudgetProgressAsync(
        int userId, int year, int month, DateOnly from, DateOnly to, decimal totalExpenses, CancellationToken ct)
    {
        var budgets = await _uow.Budgets.Query()
            .AsNoTracking()
            .Include(b => b.Category)
            .Where(b => b.UserId == userId && b.Year == year && b.Month == month)
            .ToListAsync(ct);

        if (budgets.Count == 0)
        {
            return new List<BudgetProgress>();
        }

        var spentPerCategory = await _uow.Transactions.Query()
            .AsNoTracking()
            .Where(t => t.UserId == userId
                     && t.Date >= from
                     && t.Date <= to
                     && t.Category.Type == TransactionType.Expense)
            .GroupBy(t => t.CategoryId)
            .Select(g => new { CategoryId = g.Key, Total = g.Sum(x => x.Amount) })
            .ToListAsync(ct);

        Dictionary<int, decimal> spentLookup = spentPerCategory.ToDictionary(x => x.CategoryId, x => x.Total);

        List<BudgetProgress> result = new List<BudgetProgress>();

        foreach (Budget budget in budgets)
        {
            decimal spent;

            if (budget.CategoryId.HasValue)
            {
                spentLookup.TryGetValue(budget.CategoryId.Value, out spent);
            }
            else
            {
                // Overall budget: everything spent this month counts against it
                spent = totalExpenses;
            }

            decimal percentUsed = budget.Amount == 0
                ? 0m
                : Math.Round(spent / budget.Amount * 100m, 2);

            result.Add(new BudgetProgress(
                budget.Id,
                budget.CategoryId,
                budget.Category == null ? null : budget.Category.Name,
                budget.Amount,
                spent,
                budget.Amount - spent,
                percentUsed,
                spent > budget.Amount));
        }

        return result;
    }

    private async Task<IReadOnlyList<TransactionResponse>> GetRecentTransactionsAsync(int userId, CancellationToken ct)
    {
        var transactions = await _uow.Transactions.Query()
            .AsNoTracking()
            .Include(t => t.Category)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Take(RecentTransactionCount)
            .ToListAsync(ct);

        return transactions
            .Select(t => new TransactionResponse(
                t.Id,
                t.Amount,
                t.Date,
                t.Description,
                t.CategoryId,
                t.Category == null ? string.Empty : t.Category.Name,
                t.Category == null ? string.Empty : t.Category.Type.ToString()))
            .ToList();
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

    private sealed record MonthTotals(decimal Income, decimal Expenses);
}