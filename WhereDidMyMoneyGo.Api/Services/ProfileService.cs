using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class ProfileService : IProfileService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly ILogger<ProfileService> _logger;

    public ProfileService(IUnitOfWork uow, IMapper mapper, ILogger<ProfileService> logger)
    {
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ProfileResponse> GetAsync(int userId, CancellationToken ct = default)
        => _mapper.Map<ProfileResponse>(await LoadOrThrowAsync(userId, ct));

    public async Task<ProfileResponse> UpdateAsync(
        int userId, UpdateProfileRequest request, CancellationToken ct = default)
    {
        var firstName = NormalizeName(request.FirstName, nameof(UpdateProfileRequest.FirstName));
        var lastName = NormalizeName(request.LastName, nameof(UpdateProfileRequest.LastName));

        var user = await LoadOrThrowAsync(userId, ct);

        _mapper.Map(request with { FirstName = firstName, LastName = lastName }, user);

        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Profile updated for user {UserId}", userId);
        return _mapper.Map<ProfileResponse>(user);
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
}