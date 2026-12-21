using WhereDidMyMoneyGo.Api.Dtos;

namespace WhereDidMyMoneyGo.Api.Services;

public interface ITransactionService
{
    Task<IReadOnlyList<TransactionResponse>> GetForUserInRangeAsync(
        int userId, DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<TransactionResponse> GetByIdAsync(int userId, int transactionId, CancellationToken ct = default);
    Task<TransactionResponse> CreateAsync(int userId, CreateTransactionRequest request, CancellationToken ct = default);
    Task<TransactionResponse> UpdateAsync(int userId, int transactionId, UpdateTransactionRequest request, CancellationToken ct = default);
    Task DeleteAsync(int userId, int transactionId, CancellationToken ct = default);
}