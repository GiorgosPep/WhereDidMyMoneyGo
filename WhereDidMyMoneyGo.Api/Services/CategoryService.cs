using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(IUnitOfWork uow, ILogger<CategoryService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CategoryResponse>> GetAccessibleForUserAsync(int userId, CancellationToken ct = default)
    {
        var categories = await _uow.Categories.GetAccessibleForUserAsync(userId, ct);
        return categories.Select(Map).ToList();
    }

    public async Task<CategoryResponse> GetByIdAsync(int userId, int categoryId, CancellationToken ct = default)
    {
        var category = await _uow.Categories.FirstOrDefaultAsync(c => c.Id == categoryId, ct);

        if (category == null)
        {
            throw new NotFoundException("Category", categoryId);
        }

        // UserId == null means a global category, visible to everyone
        if (category.UserId != null && category.UserId != userId)
        {
            throw new ForbiddenException();
        }

        return Map(category);
    }

    public async Task<CategoryResponse> CreateAsync(int userId, CreateCategoryRequest request, CancellationToken ct = default)
    {
        string name = NormalizeName(request.Name);

        if (!Enum.IsDefined(request.Type))
        {
            throw new ValidationException("Type", "Invalid category type.");
        }

        bool exists = await _uow.Categories.ExistsAsync(
            c => c.UserId == userId && c.Name == name && c.Type == request.Type, ct);

        if (exists)
        {
            throw new ConflictException("A category with this name and type already exists.");
        }

        Category category = new Category();
        category.Name = name;
        category.Type = request.Type;
        category.Color = request.Color;
        category.Icon = request.Icon;
        category.UserId = userId;

        await _uow.Categories.AddAsync(category, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Category {CategoryId} created for user {UserId}", category.Id, userId);

        return Map(category);
    }

    public async Task<CategoryResponse> UpdateAsync(int userId, int categoryId, UpdateCategoryRequest request, CancellationToken ct = default)
    {
        string name = NormalizeName(request.Name);

        var category = await LoadOwnedOrThrowAsync(userId, categoryId, ct);

        bool duplicate = await _uow.Categories.ExistsAsync(
            c => c.UserId == userId && c.Name == name && c.Type == category.Type && c.Id != categoryId, ct);

        if (duplicate)
        {
            throw new ConflictException("Another category with this name and type already exists.");
        }

        category.Name = name;
        category.Color = request.Color;
        category.Icon = request.Icon;

        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Category {CategoryId} updated for user {UserId}", categoryId, userId);

        return Map(category);
    }

    public async Task DeleteAsync(int userId, int categoryId, CancellationToken ct = default)
    {
        var category = await LoadOwnedOrThrowAsync(userId, categoryId, ct);

        // Transaction -> Category is a required relationship, so EF uses an INNER JOIN.
        // Soft deleting a category in use would make its transactions disappear from queries.
        bool usedInTransactions = await _uow.Transactions.ExistsAsync(t => t.CategoryId == categoryId, ct);
        bool usedInBudgets = await _uow.Budgets.ExistsAsync(b => b.CategoryId == categoryId, ct);

        if (usedInTransactions || usedInBudgets)
        {
            throw new ConflictException("Category is in use by transactions or budgets and cannot be deleted.");
        }

        _uow.Categories.Remove(category);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Category {CategoryId} deleted for user {UserId}", categoryId, userId);
    }

    private async Task<Category> LoadOwnedOrThrowAsync(int userId, int categoryId, CancellationToken ct)
    {
        var category = await _uow.Categories.FirstOrDefaultAsync(c => c.Id == categoryId, ct);

        if (category == null)
        {
            throw new NotFoundException("Category", categoryId);
        }

        // Global categories are managed by the admin, not by a regular user
        if (category.UserId != userId)
        {
            throw new ForbiddenException("You can only modify your own categories.");
        }

        return category;
    }

    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("Name", "Name is required.");
        }

        string trimmed = name.Trim();

        if (trimmed.Length > 100)
        {
            throw new ValidationException("Name", "Name cannot exceed 100 characters.");
        }

        return trimmed;
    }

    private static CategoryResponse Map(Category category)
    {
        bool isGlobal = category.UserId == null;

        return new CategoryResponse(
            category.Id,
            category.Name,
            category.Type.ToString(),
            category.Color,
            category.Icon,
            isGlobal);
    }
}