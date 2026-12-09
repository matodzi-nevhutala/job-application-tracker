using JobTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Data;

// THE DbContext (updated: now includes the ApplicationAnalyses table)
// The DbContext is the bridge between your C# classes and SQL Server.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Each DbSet<T> becomes a TABLE.
    public DbSet<User> Users => Set<User>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<ApplicationAnalysis> ApplicationAnalyses => Set<ApplicationAnalysis>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- Users table rules ----
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(256);
            entity.Property(u => u.PasswordHash).IsRequired();

            // UNIQUE INDEX: the database itself rejects a second account with the same email.
            entity.HasIndex(u => u.Email).IsUnique();
        });

        // ---- JobApplications table rules ----
        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.Property(a => a.CompanyName).IsRequired().HasMaxLength(150);
            entity.Property(a => a.JobTitle).IsRequired().HasMaxLength(150);
            entity.Property(a => a.JobUrl).HasMaxLength(500);
            entity.Property(a => a.Location).HasMaxLength(150);
            entity.Property(a => a.SalaryRange).HasMaxLength(100);

            // Store the status as readable TEXT ("Applied") instead of a number (1).
            entity.Property(a => a.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            // RELATIONSHIP: one User has many JobApplications.
            entity.HasOne(a => a.User)
                  .WithMany(u => u.Applications)
                  .HasForeignKey(a => a.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(a => a.UserId);
        });

        // ---- ApplicationAnalyses table rules (NEW) ----
        modelBuilder.Entity<ApplicationAnalysis>(entity =>
        {
            entity.Property(x => x.ResultJson).IsRequired();
            entity.Property(x => x.Provider).IsRequired().HasMaxLength(50);

            // RELATIONSHIP: each analysis belongs to one application.
            // Cascade = deleting an application also deletes its analysis.
            entity.HasOne(x => x.JobApplication)
                  .WithMany()
                  .HasForeignKey(x => x.JobApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);

            // UNIQUE: only ONE saved analysis per application (running it again replaces it).
            entity.HasIndex(x => x.JobApplicationId).IsUnique();
        });
    }
}