using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniCore.Domain.Students;
using UniCore.Infrastructure.Identity;
using UniCore.Infrastructure.Persistence.Configurations;

namespace UniCore.Infrastructure.Persistence;

public sealed class UniCoreDbContext(
    DbContextOptions<UniCoreDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Student> Students => Set<Student>();

    public DbSet<StudentPhoto> StudentPhotos => Set<StudentPhoto>();

    public DbSet<RefreshToken> RefreshTokens =>
        Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(user => user.NormalizedEmail)
            .IsUnique()
            .HasDatabaseName("EmailIndex");

        modelBuilder.ApplyConfiguration(new StudentConfiguration());
        modelBuilder.ApplyConfiguration(new StudentPhotoConfiguration());
        AcademicConfiguration.Configure(modelBuilder);
        TeacherConfiguration.Configure(modelBuilder);

        modelBuilder.ApplyConfiguration(
            new RefreshTokenConfiguration());

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("users");

            entity.Property(user => user.DisplayName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(user => user.IsActive)
                .IsRequired();

            entity.Property(user => user.CreatedAtUtc)
                .IsRequired();
        });

        modelBuilder.Entity<IdentityRole<Guid>>()
            .ToTable("roles");

        modelBuilder.Entity<IdentityUserRole<Guid>>()
            .ToTable("user_roles");

        modelBuilder.Entity<IdentityUserClaim<Guid>>()
            .ToTable("user_claims");

        modelBuilder.Entity<IdentityRoleClaim<Guid>>()
            .ToTable("role_claims");

        modelBuilder.Entity<IdentityUserLogin<Guid>>()
            .ToTable("user_logins");

        modelBuilder.Entity<IdentityUserToken<Guid>>()
            .ToTable("user_tokens");
    }
}
