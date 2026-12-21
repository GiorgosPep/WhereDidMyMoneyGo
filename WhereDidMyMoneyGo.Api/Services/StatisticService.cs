using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class StatisticsService : IStatisticsService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<StatisticsService> _logger;

    public StatisticsService(IUnitOfWork uow, ILogger<StatisticsService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<CategoryBreakdownResponse> GetCategoryBreakdownAsync(
        int userId, int year, int month, TransactionType type, CancellationToken ct = default)
    {
        ValidateYearMonth(year, month);

        DateOnly from = new DateOnly(year, month, 1);
        DateOnly to = from.AddMonths(1).AddDays(-1);

        var grouped = await _uow.Transactions.Query()
            .AsNoTracking()
            .Where(t => t.UserId == userId
                     && t.Date >= from
                     && t.Date <= to
                     && t.Category.Type == type)
            .GroupBy(t => new { t.CategoryId, t.Category.Name, t.Category.Color })
            .Select(g => new
            {
                g.Key.CategoryId,
                g.Key.Name,
                g.Key.Color,
                Amount = g.Sum(x => x.Amount),
                Count = g.Count()
            })
            .ToListAsync(ct);

        decimal total = grouped.Sum(g => g.Amount);

        List<CategoryBreakdownItem> items = grouped
            .OrderByDescending(g => g.Amount)
            .Select(g => new CategoryBreakdownItem(
                g.CategoryId,
                g.Name,
                g.Color,
                g.Amount,
                total == 0 ? 0m : Math.Round(g.Amount / total * 100m, 2),
                g.Count))
            .ToList();

        _logger.LogInformation(
            "Category breakdown for user {UserId}, {Year}-{Month}, type {Type}: {Count} categories",
            userId, year, month, type, items.Count);

        return new CategoryBreakdownResponse(year, month, type.ToString(), total, items);
    }

    public async Task<MonthlyTrendResponse> GetMonthlyTrendAsync(
        int userId, int year, CancellationToken ct = default)
    {
        ValidateYear(year);

        DateOnly from = new DateOnly(year, 1, 1);
        DateOnly to = new DateOnly(year, 12, 31);

        var grouped = await _uow.Transactions.Query()
            .AsNoTracking()
            .Where(t => t.UserId == userId && t.Date >= from && t.Date <= to)
            .GroupBy(t => new { t.Date.Month, CategoryType = t.Category.Type })
            .Select(g => new
            {
                g.Key.Month,
                g.Key.CategoryType,
                Amount = g.Sum(x => x.Amount)
            })
            .ToListAsync(ct);

        List<MonthlyTrendItem> months = new List<MonthlyTrendItem>();

        // Always return all 12 months, even the empty ones, so the chart
        // on the frontend has a continuous x-axis.
        for (int month = 1; month <= 12; month++)
        {
            decimal income = grouped
                .Where(g => g.Month == month && g.CategoryType == TransactionType.Income)
                .Sum(g => g.Amount);

            decimal expenses = grouped
                .Where(g => g.Month == month && g.CategoryType == TransactionType.Expense)
                .Sum(g => g.Amount);

            months.Add(new MonthlyTrendItem(year, month, income, expenses, income - expenses));
        }

        _logger.LogInformation("Monthly trend built for user {UserId}, year {Year}", userId, year);

        return new MonthlyTrendResponse(year, months);
    }

    private static void ValidateYearMonth(int year, int month)
    {
        ValidateYear(year);

        if (month < 1 || month > 12)
        {
            throw new ValidationException("Month", "Month must be between 1 and 12.");
        }
    }

    private static void ValidateYear(int year)
    {
        if (year < 2000 || year > 2100)
        {
            throw new ValidationException("Year", "Invalid year.");
        }
    }
}