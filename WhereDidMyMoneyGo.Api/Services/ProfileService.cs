using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class ProfileService : IProfileService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ProfileService> _logger;

    public ProfileService(IUnitOfWork uow, ILogger<ProfileService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<ProfileResponse> GetAsync(int userId, CancellationToken ct = default)
        => Map(await LoadOrThrowAsync(userId, ct));

    public async Task<ProfileResponse> UpdateAsync(
        int userId, UpdateProfileRequest request, CancellationToken ct = default)
    {
        var firstName = NormalizeName(request.FirstName, nameof(UpdateProfileRequest.FirstName));
        var lastName = NormalizeName(request.LastName, nameof(UpdateProfileRequest.LastName));

        var user = await LoadOrThrowAsync(userId, ct);

        user.FirstName = firstName;
        user.LastName = lastName;

        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Profile updated for user {UserId}", userId);
        return Map(user);
    }

    private async Task<User> LoadOrThrowAsync(int userId, CancellationToken ct)
        => await _uow.Users.Query()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("User", userId);

    private static string NormalizeName(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationException(field, "Το πεδίο είναι υποχρεωτικό.");

        var trimmed = value.Trim();

        if (trimmed.Length > 100)
            throw new ValidationException(field, "Μέγιστο μήκος 100 χαρακτήρες.");

        return trimmed;
    }

    private static ProfileResponse Map(User u) => new(
        u.Id,
        u.Email,
        u.FirstName,
        u.LastName,
        u.Role?.Name ?? string.Empty);
}