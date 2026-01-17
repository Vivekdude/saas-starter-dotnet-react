using Microsoft.EntityFrameworkCore;
using SaaSStarterKit.Core.Entities;

namespace SaaSStarterKit.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.RefreshToken).HasMaxLength(500);
        });

        modelBuilder.Entity<SubscriptionPlan>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.Features).HasMaxLength(4000);
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Plan)
                .WithMany(p => p.Subscriptions)
                .HasForeignKey(e => e.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.Property(e => e.Action).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EntityType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var freePlanId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var proPlanId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var enterprisePlanId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        modelBuilder.Entity<SubscriptionPlan>().HasData(
            new SubscriptionPlan
            {
                Id = freePlanId,
                Name = "Free",
                Description = "Perfect for getting started",
                Price = 0,
                BillingCycle = Core.Enums.BillingCycle.Monthly,
                Features = "[\"Up to 100 records\",\"Basic support\",\"1 user\"]",
                IsActive = true,
                SortOrder = 1,
                CreatedAt = DateTime.UtcNow
            },
            new SubscriptionPlan
            {
                Id = proPlanId,
                Name = "Pro",
                Description = "For growing teams",
                Price = 29.99m,
                BillingCycle = Core.Enums.BillingCycle.Monthly,
                Features = "[\"Unlimited records\",\"Priority support\",\"Up to 10 users\",\"API access\",\"Advanced analytics\"]",
                IsActive = true,
                SortOrder = 2,
                CreatedAt = DateTime.UtcNow
            },
            new SubscriptionPlan
            {
                Id = enterprisePlanId,
                Name = "Enterprise",
                Description = "For large organizations",
                Price = 99.99m,
                BillingCycle = Core.Enums.BillingCycle.Monthly,
                Features = "[\"Everything in Pro\",\"Unlimited users\",\"Dedicated support\",\"Custom integrations\",\"SLA guarantee\",\"SSO support\"]",
                IsActive = true,
                SortOrder = 3,
                CreatedAt = DateTime.UtcNow
            }
        );

        var adminId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = adminId,
                Email = "admin@example.com",
                PasswordHash = "$2a$11$K8GlmF1QJNPxQI.dVhG7ue8QUVqM.V6K5p6T5xLz5X5X5X5X5X5X.", // Password: Admin123!
                FirstName = "System",
                LastName = "Admin",
                Role = Core.Enums.UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
