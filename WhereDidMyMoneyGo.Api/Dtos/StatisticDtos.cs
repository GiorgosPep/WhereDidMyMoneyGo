namespace WhereDidMyMoneyGo.Api.Dtos;

public record CategoryBreakdownResponse(
    int Year,
    int Month,
    string Type,
    decimal Total,
    IReadOnlyList<CategoryBreakdownItem> Items);

public record CategoryBreakdownItem(
    int CategoryId,
    string CategoryName,
    string? Color,
    decimal Amount,
    decimal Percentage,
    int TransactionCount);

public record MonthlyTrendResponse(
    int Year,
    IReadOnlyList<MonthlyTrendItem> Months);

public record MonthlyTrendItem(
    int Year,
    int Month,
    decimal Income,
    decimal Expenses,
    decimal Balance);