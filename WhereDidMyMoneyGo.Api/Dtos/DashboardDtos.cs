namespace WhereDidMyMoneyGo.Api.Dtos;

public record DashboardResponse(
    int Year,
    int Month,
    decimal TotalIncome,
    decimal TotalExpenses,
    decimal Balance,
    MonthComparison PreviousMonth,
    IReadOnlyList<BudgetProgress> Budgets,
    IReadOnlyList<TransactionResponse> RecentTransactions);

public record MonthComparison(
    decimal PreviousIncome,
    decimal PreviousExpenses,
    decimal IncomeChange,
    decimal ExpensesChange,
    decimal? IncomeChangePercent,
    decimal? ExpensesChangePercent);

public record BudgetProgress(
    int BudgetId,
    int? CategoryId,
    string? CategoryName,
    decimal BudgetAmount,
    decimal SpentAmount,
    decimal RemainingAmount,
    decimal PercentUsed,
    bool IsExceeded);