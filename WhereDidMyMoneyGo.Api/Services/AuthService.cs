using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Core.Security;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;
    private readonly bool _allowRoleSelection;

    public AuthService(
        IUnitOfWork uow,
        IPasswordHasher hasher,
        ITokenService tokenService,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _uow = uow;
        _hasher = hasher;
        _tokenService = tokenService;
        _logger = logger;
        _allowRoleSelection = configuration.GetValue<bool>("Auth:AllowRoleSelectionOnRegister");
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        string email = EmailPolicy.Normalize(request.Email);

        EmailPolicy.Validate(email, "Email");
        PasswordPolicy.Validate(request.Password, "Password");
        ValidateName(request.FirstName, "FirstName");
        ValidateName(request.LastName, "LastName");

        if (await _uow.Users.EmailExistsAsync(email, ct))
        {
            throw new ConflictException("An account with this email already exists.");
        }

        string roleName = ResolveRequestedRoleName(request.Role);

        Role role = await _uow.Roles.GetByNameWithCapabilitiesAsync(roleName, ct)
            ?? throw new InvalidOperationException(
                $"Role '{roleName}' was not found. Did the migrations run with the seed data?");

        User user = new User();
        user.Email = email;
        user.PasswordHash = _hasher.Hash(request.Password);
        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.IsActive = true;
        user.RoleId = role.Id;
        user.Role = role;

        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("User {UserId} registered with email {Email} as {Role}", user.Id, email, role.Name);

        return BuildAuthResponse(user, role);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        string email = EmailPolicy.Normalize(request.Email);

        User? user = await _uow.Users.GetByEmailWithRoleAndCapabilitiesAsync(email, ct);

        // Ίδιο μήνυμα για "δεν υπάρχει χρήστης" και "λάθος κωδικός":
        // αλλιώς δίνουμε τρόπο να μαντέψει κανείς ποια emails υπάρχουν.
        if (user == null || !_hasher.Verify(request.Password, user.PasswordHash))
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

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------

    /// <summary>
    /// Επιτρέπει επιλογή ρόλου στην εγγραφή μόνο όταν το Auth:AllowRoleSelectionOnRegister
    /// είναι true. Σε οποιοδήποτε άλλο περιβάλλον το αίτημα αγνοείται και ο χρήστης
    /// δημιουργείται πάντα ως απλός User.
    /// </summary>
    private string ResolveRequestedRoleName(string? requestedRole)
    {
        if (!_allowRoleSelection || string.IsNullOrWhiteSpace(requestedRole))
        {
            return RoleNames.User;
        }

        string normalized = requestedRole.Trim();

        if (string.Equals(normalized, RoleNames.Admin, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
                "Self-registration as Admin is enabled (Auth:AllowRoleSelectionOnRegister). " +
                "This must never be true outside development.");

            return RoleNames.Admin;
        }

        // Ό,τι άλλο σταλεί, πέφτει πίσω στον ασφαλή ρόλο
        return RoleNames.User;
    }

    private AuthResponse BuildAuthResponse(User user, Role role)
    {
        List<string> capabilities = role.RoleCapabilities
            .Select(rc => rc.Capability.Code)
            .OrderBy(code => code)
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

    private static void ValidateName(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException(fieldName, "This field is required.");
        }

        if (value.Length > 100)
        {
            throw new ValidationException(fieldName, "Maximum length is 100 characters.");
        }
    }
}