namespace WhereDidMyMoneyGo.Api.Dtos;

public record BudgetResponse(
    int Id,
    int Year,
    int Month,
    decimal Amount,
    int? CategoryId,
    string? CategoryName);

public record CreateBudgetRequest(
    int Year,
    int Month,
    decimal Amount,
    int? CategoryId);

public record UpdateBudgetRequest(decimal Amount);