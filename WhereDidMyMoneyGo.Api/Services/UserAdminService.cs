using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Core.Security;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Services;

public class UserAdminService : IUserAdminService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _hasher;
    private readonly ILogger<UserAdminService> _logger;

    public UserAdminService(IUnitOfWork uow, IMapper mapper, IPasswordHasher hasher, ILogger<UserAdminService> logger)
    {
        _uow = uow;
        _mapper = mapper;
        _hasher = hasher;
        _logger = logger;
    }

    public async Task<IReadOnlyList<AdminUserResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await _uow.Users.Query()
            .AsNoTracking()
            .Include(u => u.Role)
            .OrderBy(u => u.Email)
            .ToListAsync(ct);

        return _mapper.Map<List<AdminUserResponse>>(users);
    }

    public async Task<AdminUserResponse> GetByIdAsync(int userId, CancellationToken ct = default)
    {
        var user = await LoadOrThrowAsync(userId, ct);
        return _mapper.Map<AdminUserResponse>(user);
    }

    public async Task<AdminUserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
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

        Role role = await ResolveRoleAsync(request.Role, ct);

        User user = _mapper.Map<User>(request);
        user.Email = email;
        user.PasswordHash = _hasher.Hash(request.Password);
        user.IsActive = true;
        user.RoleId = role.Id;
        user.Role = role;

        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Admin created user {UserId} with role {Role}", user.Id, role.Name);

        return _mapper.Map<AdminUserResponse>(user);
    }

    public async Task<AdminUserResponse> UpdateRoleAsync(
        int userId, string roleName, int actingAdminId, CancellationToken ct = default)
    {
        // Αν ο admin μπορούσε να υποβιβάσει τον εαυτό του,
        // θα μπορούσε να κλειδωθεί έξω από το σύστημα.
        if (userId == actingAdminId)
        {
            throw new ForbiddenException("You cannot change your own role.");
        }

        User user = await LoadOrThrowAsync(userId, ct);
        Role role = await ResolveRoleAsync(roleName, ct);

        user.RoleId = role.Id;
        user.Role = role;

        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Admin changed role of user {UserId} to {Role}", userId, role.Name);

        return _mapper.Map<AdminUserResponse>(user);
    }

    public async Task<AdminUserResponse> SetActiveAsync(
        int userId, bool isActive, int actingAdminId, CancellationToken ct = default)
    {
        if (userId == actingAdminId)
        {
            throw new ForbiddenException("You cannot deactivate your own account.");
        }

        User user = await LoadOrThrowAsync(userId, ct);
        user.IsActive = isActive;

        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Admin set user {UserId} active = {IsActive}", userId, isActive);

        return _mapper.Map<AdminUserResponse>(user);
    }

    public async Task DeleteAsync(int userId, int actingAdminId, CancellationToken ct = default)
    {
        if (userId == actingAdminId)
        {
            throw new ForbiddenException("You cannot delete your own account.");
        }

        User user = await LoadOrThrowAsync(userId, ct);

        // Soft delete μέσω του SaveChanges του DbContext
        _uow.Users.Remove(user);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Admin deleted user {UserId}", userId);
    }

    public async Task<IReadOnlyList<RoleResponse>> GetRolesAsync(CancellationToken ct = default)
    {
        var roles = await _uow.Roles.Query()
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .ToListAsync(ct);

        return _mapper.Map<List<RoleResponse>>(roles);
    }

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------

    private async Task<User> LoadOrThrowAsync(int userId, CancellationToken ct)
    {
        User? user = await _uow.Users.Query()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);

        if (user == null)
        {
            throw new NotFoundException("User", userId);
        }

        return user;
    }

    private async Task<Role> ResolveRoleAsync(string roleName, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(roleName))
        {
            throw new ValidationException("Role", "Role is required.");
        }

        string normalized = roleName.Trim();

        Role? role = await _uow.Roles.FirstOrDefaultAsync(r => r.Name == normalized, ct);

        if (role == null)
        {
            throw new ValidationException("Role", $"Role '{normalized}' was not found.");
        }

        return role;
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