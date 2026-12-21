namespace WhereDidMyMoneyGo.Api.Dtos;

public record TransactionResponse(
    int Id,
    decimal Amount,
    DateOnly Date,
    string? Description,
    int CategoryId,
    string CategoryName,
    string Type);

public record CreateTransactionRequest(
    decimal Amount,
    DateOnly Date,
    string? Description,
    int CategoryId);

public record UpdateTransactionRequest(
    decimal Amount,
    DateOnly Date,
    string? Description,
    int CategoryId);