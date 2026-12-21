using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Dtos;

public record CategoryResponse(
    int Id,
    string Name,
    string Type,
    string? Color,
    string? Icon,
    bool IsGlobal);

public record CreateCategoryRequest(
    string Name,
    TransactionType Type,
    string? Color,
    string? Icon);

public record UpdateCategoryRequest(
    string Name,
    string? Color,
    string? Icon);