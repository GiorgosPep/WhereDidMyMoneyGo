using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Core.Middleware;
using WhereDidMyMoneyGo.Api.Core.Security;
using WhereDidMyMoneyGo.Api.Data;
using WhereDidMyMoneyGo.Api.Repositories;
using WhereDidMyMoneyGo.Api.Services;
using WhereDidMyMoneyGo.Api.UnitOfWork;

namespace WhereDidMyMoneyGo.Api.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IBudgetRepository, BudgetRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        services.AddScoped<IUserAdminService, UserAdminService>();

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        JwtSettings settings = new JwtSettings();
        configuration.GetSection(JwtSettings.SectionName).Bind(settings);
        settings.Secret = settings.Secret.ResolvePlaceholders();

        if (settings.Secret.Length < 32)
        {
            throw new InvalidOperationException("JWT secret must be at least 32 characters long.");
        }

        services.Configure<JwtSettings>(options =>
        {
            options.Issuer = settings.Issuer;
            options.Audience = settings.Audience;
            options.Secret = settings.Secret;
            options.AccessTokenMinutes = settings.AccessTokenMinutes;
        });

        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            // Without this, .NET renames short claim names to long URIs
            // and User.FindFirst("uid") would find nothing.
            options.MapInboundClaims = false;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = settings.Issuer,

                ValidateAudience = true,
                ValidAudience = settings.Audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret)),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30),

                NameClaimType = AppClaimTypes.Email,
                RoleClaimType = AppClaimTypes.Role
            };
        });

        return services;
    }

    public static IServiceCollection AddCapabilityAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            // One policy per capability. The policy name is the capability code,
            // so controllers use: [Authorize(Policy = CapabilityCodes.BudgetsManage)]
            foreach (string code in CapabilityCodes.All)
            {
                options.AddPolicy(code, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(AppClaimTypes.Capability, code);
                });
            }
        });

        return services;
    }

    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        string[] origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                if (origins.Length > 0)
                {
                    policy.WithOrigins(origins);
                }

                policy.AllowAnyHeader();
                policy.AllowAnyMethod();
            });
        });

        return services;
    }

    //public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    //{
    //    services.AddEndpointsApiExplorer();
    //    services.AddSwaggerGen();

    //    return services;
    //}

    public static IServiceCollection AddGlobalExceptionHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}