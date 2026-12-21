using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<TransactionService> _logger;

    public TransactionService(IUnitOfWork uow, ILogger<TransactionService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<IReadOnlyList<TransactionResponse>> GetForUserInRangeAsync(
        int userId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        if (from > to)
            throw new ValidationException("DateRange",
                "Η αρχική ημερομηνία πρέπει να είναι πριν ή ίδια με την τελική.");

        var items = await _uow.Transactions.GetForUserInRangeAsync(userId, from, to, ct);
        return items.Select(t => Map(t, t.Category)).ToList();
    }

    public async Task<TransactionResponse> GetByIdAsync(
        int userId, int transactionId, CancellationToken ct = default)
    {
        var tx = await LoadOwnedOrThrowAsync(userId, transactionId, ct);
        return Map(tx, tx.Category);
    }

    public async Task<TransactionResponse> CreateAsync(
        int userId, CreateTransactionRequest request, CancellationToken ct = default)
    {
        ValidateAmount(request.Amount);

        var category = await ResolveAccessibleCategoryAsync(userId, request.CategoryId, ct);

        var tx = new Transaction
        {
            UserId = userId,
            Amount = request.Amount,
            Date = request.Date,
            Description = request.Description?.Trim(),
            CategoryId = category.Id
        };

        await _uow.Transactions.AddAsync(tx, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Transaction {TransactionId} created for user {UserId}", tx.Id, userId);
        return Map(tx, category);
    }

    public async Task<TransactionResponse> UpdateAsync(
        int userId, int transactionId, UpdateTransactionRequest request, CancellationToken ct = default)
    {
        ValidateAmount(request.Amount);

        var tx = await LoadOwnedOrThrowAsync(userId, transactionId, ct);
        var category = await ResolveAccessibleCategoryAsync(userId, request.CategoryId, ct);

        tx.Amount = request.Amount;
        tx.Date = request.Date;
        tx.Description = request.Description?.Trim();
        tx.CategoryId = category.Id;

        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Transaction {TransactionId} updated for user {UserId}", tx.Id, userId);
        return Map(tx, category);
    }

    public async Task DeleteAsync(int userId, int transactionId, CancellationToken ct = default)
    {
        var tx = await LoadOwnedOrThrowAsync(userId, transactionId, ct);

        _uow.Transactions.Remove(tx);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Transaction {TransactionId} deleted for user {UserId}", transactionId, userId);
    }

    // -------- helpers --------

    private async Task<Transaction> LoadOwnedOrThrowAsync(int userId, int transactionId, CancellationToken ct)
    {
        var tx = await _uow.Transactions.Query()
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == transactionId, ct)
            ?? throw new NotFoundException("Transaction", transactionId);

        if (tx.UserId != userId)
            throw new ForbiddenException();

        return tx;
    }

    private async Task<Category> ResolveAccessibleCategoryAsync(int userId, int categoryId, CancellationToken ct)
    {
        var category = await _uow.Categories
            .FirstOrDefaultAsync(c => c.Id == categoryId, ct)
            ?? throw new ValidationException(
                nameof(CreateTransactionRequest.CategoryId), "Η κατηγορία δε βρέθηκε.");

        // null UserId = γενική κατηγορία, προσβάσιμη από όλους
        if (category.UserId is not null && category.UserId != userId)
            throw new ForbiddenException("Η κατηγορία δεν ανήκει στον χρήστη.");

        return category;
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
            throw new ValidationException(nameof(CreateTransactionRequest.Amount),
                "Το ποσό πρέπει να είναι μεγαλύτερο του μηδενός.");
    }

    private static TransactionResponse Map(Transaction t, Category? category) => new(
        t.Id,
        t.Amount,
        t.Date,
        t.Description,
        t.CategoryId,
        category?.Name ?? "(άγνωστη κατηγορία)",
        category?.Type.ToString() ?? "Unknown");
}