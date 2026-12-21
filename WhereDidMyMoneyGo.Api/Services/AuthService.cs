using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Core.Security;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class AuthService : IAuthService
{
    private const int MinPasswordLength = 8;

    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUnitOfWork uow,
        IPasswordHasher hasher,
        ITokenService tokenService,
        ILogger<AuthService> logger)
    {
        _uow = uow;
        _hasher = hasher;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);

        ValidateEmail(email);
        ValidatePassword(request.Password);
        ValidateName(request.FirstName, nameof(RegisterRequest.FirstName));
        ValidateName(request.LastName, nameof(RegisterRequest.LastName));

        if (await _uow.Users.EmailExistsAsync(email, ct))
            throw new ConflictException("Υπάρχει ήδη λογαριασμός με αυτό το email.");

        var userRole = await _uow.Roles.GetByNameWithCapabilitiesAsync(RoleNames.User, ct)
            ?? throw new InvalidOperationException(
                $"Ο ρόλος '{RoleNames.User}' δε βρέθηκε. Έτρεξαν τα migrations με τα seed data;");

        var user = new User
        {
            Email = email,
            PasswordHash = _hasher.Hash(request.Password),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            IsActive = true,
            RoleId = userRole.Id,
            Role = userRole
        };

        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("User {UserId} registered with email {Email}", user.Id, email);

        return BuildAuthResponse(user, userRole);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);

        var user = await _uow.Users.GetByEmailWithRoleAndCapabilitiesAsync(email, ct);

        // Σημαντικό: ίδιο μήνυμα για "δεν υπάρχει χρήστης" και "λάθος password".
        // Αλλιώς δίνουμε σε επιτιθέμενο τρόπο να μαντέψει ποια emails υπάρχουν.
        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for email {Email}", email);
            throw new UnauthorizedException("Λανθασμένο email ή κωδικός.");
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login attempt on deactivated account {UserId}", user.Id);
            throw new ForbiddenException("Ο λογαριασμός σας είναι απενεργοποιημένος.");
        }

        _logger.LogInformation("User {UserId} logged in", user.Id);

        return BuildAuthResponse(user, user.Role);
    }

    // -------- helpers --------

    private AuthResponse BuildAuthResponse(User user, Role role)
    {
        var capabilities = role.RoleCapabilities
            .Select(rc => rc.Capability.Code)
            .OrderBy(c => c)
            .ToList();

        var (token, expiresAt) = _tokenService.GenerateAccessToken(user, capabilities);

        return new AuthResponse(
            token,
            expiresAt,
            new AuthenticatedUser(
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                role.Name,
                capabilities));
    }

    private static string NormalizeEmail(string email)
        => (email ?? string.Empty).Trim().ToLowerInvariant();

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationException(nameof(RegisterRequest.Email), "Το email είναι υποχρεωτικό.");

        if (email.Length > 256)
            throw new ValidationException(nameof(RegisterRequest.Email), "Το email είναι πολύ μεγάλο.");

        if (!MailAddress.TryCreate(email, out _))
            throw new ValidationException(nameof(RegisterRequest.Email), "Μη έγκυρη μορφή email.");
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ValidationException(nameof(RegisterRequest.Password), "Ο κωδικός είναι υποχρεωτικός.");

        if (password.Length < MinPasswordLength)
            throw new ValidationException(nameof(RegisterRequest.Password),
                $"Ο κωδικός πρέπει να έχει τουλάχιστον {MinPasswordLength} χαρακτήρες.");

        if (!password.Any(char.IsDigit) || !password.Any(char.IsLetter))
            throw new ValidationException(nameof(RegisterRequest.Password),
                "Ο κωδικός πρέπει να περιέχει τουλάχιστον ένα γράμμα και έναν αριθμό.");
    }

    private static void ValidateName(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationException(field, "Το πεδίο είναι υποχρεωτικό.");

        if (value.Length > 100)
            throw new ValidationException(field, "Μέγιστο μήκος 100 χαρακτήρες.");
    }
}