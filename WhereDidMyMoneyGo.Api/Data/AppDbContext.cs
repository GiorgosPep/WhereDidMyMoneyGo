using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Data;

public class AppDbContext : DbContext
{
    // Σταθερή ημερομηνία για τα seed data. Με DateTime.UtcNow κάθε migration
    // θα έβλεπε "αλλαγή" και θα ξαναέγραφε τα δεδομένα.
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Capability> Capabilities => Set<Capability>();
    public DbSet<RoleCapability> RoleCapabilities => Set<RoleCapability>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Budget> Budgets => Set<Budget>();

    // ---------------------------------------------------------------
    // Audit πεδία & soft delete
    // (τα υπόλοιπα overloads του SaveChanges καλούν αυτά τα δύο)
    // ---------------------------------------------------------------
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditInfo();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplyAuditInfo()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>().ToList())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.Created = now;
                    entry.Entity.Modified = now;
                    entry.Entity.IsDeleted = false;
                    entry.Entity.DeletedAt = null;
                    break;

                case EntityState.Modified:
                    entry.Property(x => x.Modified).CurrentValue = now;
                    entry.Property(x => x.Created).IsModified = false;
                    break;

                case EntityState.Deleted:
                    // Soft delete: αντί για DELETE, UPDATE μόνο στα πεδία διαγραφής.
                    // Το Unchanged εξασφαλίζει ότι δεν θα γραφτεί κανένα άλλο πεδίο.
                    entry.State = EntityState.Unchanged;

                    entry.Property(x => x.IsDeleted).CurrentValue = true;
                    entry.Property(x => x.DeletedAt).CurrentValue = now;
                    entry.Property(x => x.Modified).CurrentValue = now;

                    entry.Property(x => x.IsDeleted).IsModified = true;
                    entry.Property(x => x.DeletedAt).IsModified = true;
                    entry.Property(x => x.Modified).IsModified = true;
                    break;
            }
        }
    }

    // ---------------------------------------------------------------
    // Model configuration
    // ---------------------------------------------------------------
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureRole(modelBuilder);
        ConfigureCapability(modelBuilder);
        ConfigureRoleCapability(modelBuilder);
        ConfigureUser(modelBuilder);
        ConfigureCategory(modelBuilder);
        ConfigureTransaction(modelBuilder);
        ConfigureBudget(modelBuilder);
    }

    private static void ConfigureRole(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("Roles");
            e.HasKey(x => x.Id);
            e.HasQueryFilter(x => !x.IsDeleted);

            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Name).IsUnique().HasFilter("[IsDeleted] = 0");

            e.HasData(
                new Role { Id = 1, Name = RoleNames.Admin, Created = SeedDate, Modified = SeedDate },
                new Role { Id = 2, Name = RoleNames.User, Created = SeedDate, Modified = SeedDate });
        });
    }

    private static void ConfigureCapability(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Capability>(e =>
        {
            e.ToTable("Capabilities");
            e.HasKey(x => x.Id);
            e.HasQueryFilter(x => !x.IsDeleted);

            e.Property(x => x.Code).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");
            e.Property(x => x.Description).HasMaxLength(250);

            e.HasData(
                new Capability { Id = 1, Code = CapabilityCodes.TransactionsManage, Description = "Διαχείριση προσωπικών συναλλαγών", Created = SeedDate, Modified = SeedDate },
                new Capability { Id = 2, Code = CapabilityCodes.CategoriesManage, Description = "Διαχείριση προσωπικών κατηγοριών", Created = SeedDate, Modified = SeedDate },
                new Capability { Id = 3, Code = CapabilityCodes.BudgetsManage, Description = "Διαχείριση προϋπολογισμών", Created = SeedDate, Modified = SeedDate },
                new Capability { Id = 4, Code = CapabilityCodes.StatisticsView, Description = "Προβολή dashboard και στατιστικών", Created = SeedDate, Modified = SeedDate },
                new Capability { Id = 5, Code = CapabilityCodes.ProfileManage, Description = "Προβολή και επεξεργασία προφίλ", Created = SeedDate, Modified = SeedDate },
                new Capability { Id = 6, Code = CapabilityCodes.UsersManage, Description = "Διαχείριση λογαριασμών χρηστών", Created = SeedDate, Modified = SeedDate },
                new Capability { Id = 7, Code = CapabilityCodes.GlobalCategoriesManage, Description = "Διαχείριση γενικών κατηγοριών", Created = SeedDate, Modified = SeedDate },
                new Capability { Id = 8, Code = CapabilityCodes.RolesManage, Description = "Διαχείριση ρόλων και δικαιωμάτων", Created = SeedDate, Modified = SeedDate });
        });
    }

    private static void ConfigureRoleCapability(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoleCapability>(e =>
        {
            e.ToTable("RoleCapabilities");
            e.HasKey(x => new { x.RoleId, x.CapabilityId });

            // Κρύβει τις αναθέσεις όταν ο ρόλος ή το capability είναι soft-deleted
            e.HasQueryFilter(x => !x.Role.IsDeleted && !x.Capability.IsDeleted);

            e.HasOne(x => x.Role)
             .WithMany(r => r.RoleCapabilities)
             .HasForeignKey(x => x.RoleId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Capability)
             .WithMany(c => c.RoleCapabilities)
             .HasForeignKey(x => x.CapabilityId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasData(
                // Admin
                new RoleCapability { RoleId = 1, CapabilityId = 5 },
                new RoleCapability { RoleId = 1, CapabilityId = 6 },
                new RoleCapability { RoleId = 1, CapabilityId = 7 },
                new RoleCapability { RoleId = 1, CapabilityId = 8 },
                // User
                new RoleCapability { RoleId = 2, CapabilityId = 1 },
                new RoleCapability { RoleId = 2, CapabilityId = 2 },
                new RoleCapability { RoleId = 2, CapabilityId = 3 },
                new RoleCapability { RoleId = 2, CapabilityId = 4 },
                new RoleCapability { RoleId = 2, CapabilityId = 5 });
        });
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);
            e.HasQueryFilter(x => !x.IsDeleted);

            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.HasIndex(x => x.Email).IsUnique().HasFilter("[IsDeleted] = 0");
            e.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
            e.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            e.Property(x => x.LastName).HasMaxLength(100).IsRequired();

            e.HasOne(x => x.Role)
             .WithMany(r => r.Users)
             .HasForeignKey(x => x.RoleId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureCategory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.ToTable("Categories");
            e.HasKey(x => x.Id);
            e.HasQueryFilter(x => !x.IsDeleted);

            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(20).IsRequired();
            e.Property(x => x.Color).HasMaxLength(7);   // #RRGGBB
            e.Property(x => x.Icon).HasMaxLength(50);

            // Μοναδικό όνομα ανά χρήστη και τύπο, μόνο για ενεργές εγγραφές.
            // Ο SQL Server θεωρεί τα NULL ίσα στο unique index, οπότε ελέγχονται
            // και οι γενικές κατηγορίες (UserId = null).
            e.HasIndex(x => new { x.UserId, x.Name, x.Type })
             .IsUnique()
             .HasFilter("[IsDeleted] = 0");

            e.HasOne(x => x.User)
             .WithMany(u => u.Categories)
             .HasForeignKey(x => x.UserId)
             .IsRequired(false)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureTransaction(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(e =>
        {
            e.ToTable("Transactions", t =>
                t.HasCheckConstraint("CK_Transactions_Amount_Positive", "[Amount] > 0"));
            e.HasKey(x => x.Id);
            e.HasQueryFilter(x => !x.IsDeleted);

            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.Description).HasMaxLength(500);

            e.HasIndex(x => new { x.UserId, x.Date });

            e.HasOne(x => x.User)
             .WithMany(u => u.Transactions)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Category)
             .WithMany(c => c.Transactions)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureBudget(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Budget>(e =>
        {
            e.ToTable("Budgets", t =>
            {
                t.HasCheckConstraint("CK_Budgets_Month_Range", "[Month] BETWEEN 1 AND 12");
                t.HasCheckConstraint("CK_Budgets_Amount_Positive", "[Amount] > 0");
            });
            e.HasKey(x => x.Id);
            e.HasQueryFilter(x => !x.IsDeleted);

            e.Property(x => x.Amount).HasPrecision(18, 2);

            // Ένα ενεργό budget ανά χρήστη / κατηγορία / μήνα
            // (και ένα μόνο συνολικό, με CategoryId = null)
            e.HasIndex(x => new { x.UserId, x.CategoryId, x.Year, x.Month })
             .IsUnique()
             .HasFilter("[IsDeleted] = 0");

            e.HasOne(x => x.User)
             .WithMany(u => u.Budgets)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Category)
             .WithMany(c => c.Budgets)
             .HasForeignKey(x => x.CategoryId)
             .IsRequired(false)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}