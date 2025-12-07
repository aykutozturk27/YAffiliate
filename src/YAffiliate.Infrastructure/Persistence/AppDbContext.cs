using Microsoft.EntityFrameworkCore;
using YAffiliate.Domain.Concrete.Referrals;
using YAffiliate.Domain.Concrete.Security;
using YAffiliate.Domain.Concrete.Users;

namespace YAffiliate.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<LoginAttempt> LoginAttempts => Set<LoginAttempt>();
    public DbSet<ReferralLink> ReferralLinks => Set<ReferralLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Basit konfigürasyonlar

        // USER CONFIGURATION
        modelBuilder.Entity<User>(b =>
        {
            b.HasIndex(x => x.Email).IsUnique();
            b.Property(x => x.Email).IsRequired().HasMaxLength(256);

            b.Property(x => x.PasswordHash).IsRequired().HasMaxLength(512);
            b.Property(x => x.PasswordSalt).IsRequired().HasMaxLength(512);

            b.Property(u => u.RoleName).IsRequired().HasMaxLength(64);

            b.HasIndex(u => u.RoleName);

            b.Property(u => u.ReferralCode)
             .HasMaxLength(64);

            b.HasIndex(u => u.ReferralCode);

            b.Property(x => x.CreatedAt).IsRequired();
        });

        // REFERRAL LINK CONFIGURATION
        modelBuilder.Entity<ReferralLink>(b =>
        {
            b.HasIndex(x => x.Code).IsUnique();

            b.HasIndex(r => r.ManagerUserId);

            b.Property(x => x.Code).IsRequired().HasMaxLength(64);

            b.Property(x => x.CreatedAt).IsRequired();
        });

        // LOGIN ATTEMPT CONFIGURATION
        modelBuilder.Entity<LoginAttempt>(b =>
        {
            b.Property(x => x.IpAddress).IsRequired().HasMaxLength(64);
            b.Property(x => x.Email).HasMaxLength(256);

            modelBuilder.Entity<LoginAttempt>()
                .HasIndex(l => l.IpAddress);

            modelBuilder.Entity<LoginAttempt>()
                .HasIndex(l => l.Email);
        });
    }
}
