using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Core.Security;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services, CancellationToken ct = default)
    {
        // 1. Φτιάχνουμε ένα DI scope.
        //    Ο AppDbContext είναι Scoped — υπάρχει ανά HTTP request.
        //    Εδώ όμως τρέχουμε στο startup, όπου δεν υπάρχει request,
        //    οπότε φτιάχνουμε χειροκίνητα ένα scope.
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
                                          .CreateLogger(nameof(DatabaseSeeder));

        // 2. Διαβάζουμε τα credentials από το .env
        var email = Environment.GetEnvironmentVariable("ADMIN_EMAIL")?.Trim().ToLowerInvariant();
        var password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "ADMIN_EMAIL/ADMIN_PASSWORD δεν έχουν οριστεί στο .env — ο admin seed παραλείπεται.");
            return;
        }

        // 3. Υπάρχει ήδη; Τότε δεν κάνουμε τίποτα.
        if (await context.Users.AnyAsync(u => u.Email == email, ct))
        {
            logger.LogInformation("Ο admin {Email} υπάρχει ήδη.", email);
            return;
        }

        // 4. Βρίσκουμε τον ρόλο Admin (ήρθε από τα seed data του migration)
        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.Admin, ct);

        if (adminRole is null)
        {
            logger.LogError("Ο ρόλος '{Role}' δε βρέθηκε. Έτρεξαν τα migrations;", RoleNames.Admin);
            return;
        }

        // 5. Δημιουργία. Το hash γίνεται εδώ, στη μνήμη — ο καθαρός κωδικός
        //    δεν αποθηκεύεται πουθενά.
        context.Users.Add(new User
        {
            Email = email,
            PasswordHash = hasher.Hash(password),
            FirstName = "System",
            LastName = "Administrator",
            IsActive = true,
            RoleId = adminRole.Id
        });

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Δημιουργήθηκε ο admin {Email}.", email);
    }
}