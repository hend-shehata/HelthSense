using HealthSense.Models;
using Microsoft.EntityFrameworkCore;
using Monitor = HealthSense.Models.Monitor;

namespace HealthSense.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Monitor> Monitors => Set<Monitor>();
    public DbSet<MonitoringRelationship> MonitoringRelationships => Set<MonitoringRelationship>();
    public DbSet<MedicalItem> MedicalItems => Set<MedicalItem>();
    public DbSet<PatientMedicalItem> PatientMedicalItems => Set<PatientMedicalItem>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<ExternalLogin> ExternalLogins => Set<ExternalLogin>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.UserCode).IsUnique();
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Patient).WithOne(p => p.User).HasForeignKey<Patient>(p => p.UserId);
            e.HasOne(x => x.Monitor).WithOne(m => m.User).HasForeignKey<Monitor>(m => m.UserId);
        });

        // ===== Auth tables =====
        b.Entity<RefreshToken>().HasIndex(x => x.TokenHash).IsUnique();
        b.Entity<PasswordResetToken>().HasIndex(x => x.TokenHash).IsUnique();
        b.Entity<ExternalLogin>().HasIndex(x => new { x.Provider, x.ProviderUserId }).IsUnique();

        // ===== Medical items (الداتا بتتعمل من MedicalItemSeeder) =====
        b.Entity<MedicalItem>(e =>
        {
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Name).HasMaxLength(150);
            e.HasIndex(x => new { x.Type, x.Name }).IsUnique();
        });

        b.Entity<PatientMedicalItem>(e =>
        {
            e.HasKey(x => new { x.PatientId, x.ItemId });
            e.HasOne(x => x.Patient).WithMany(p => p.MedicalItems)
                .HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Item).WithMany(i => i.PatientItems)
                .HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Restrict);
        });

        // ===== Monitoring relationships =====
        b.Entity<MonitoringRelationship>(e =>
        {
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.RequestedBy).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.RelationshipType).HasMaxLength(50);

            e.HasOne(x => x.Patient).WithMany(p => p.MonitoringRelationships)
                .HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Monitor).WithMany(m => m.MonitoringRelationships)
                .HasForeignKey(x => x.MonitorId).OnDelete(DeleteBehavior.NoAction);

          e.HasIndex(x => new { x.PatientId, x.MonitorId })
                .IsUnique().HasFilter("[Status] IN ('Pending','Accepted')");
        });
    }
}