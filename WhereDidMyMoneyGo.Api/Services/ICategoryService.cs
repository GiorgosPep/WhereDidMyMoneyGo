using WhereDidMyMoneyGo.Api.Dtos;

namespace WhereDidMyMoneyGo.Api.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryResponse>> GetAccessibleForUserAsync(int userId, CancellationToken ct = default);
    Task<CategoryResponse> GetByIdAsync(int userId, int categoryId, CancellationToken ct = default);
    Task<CategoryResponse> CreateAsync(int userId, CreateCategoryRequest request, CancellationToken ct = default);
    Task<CategoryResponse> UpdateAsync(int userId, int categoryId, UpdateCategoryRequest request, CancellationToken ct = default);
    Task DeleteAsync(int userId, int categoryId, CancellationToken ct = default);
}