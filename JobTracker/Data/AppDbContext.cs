using JobTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Data;

// STEP 4 - THE DbContext
// The DbContext is the bridge between your C# classes and SQL Server.
// You describe your tables here, and EF Core writes the SQL for you.
public class AppDbContext : DbContext
{
    // Program.cs hands us the settings (which database, which connection string)
    // and we pass them up to the base DbContext class.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Each DbSet<T> becomes a TABLE.
    public DbSet<User> Users => Set<User>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    // Extra rules for how the tables are built. Without these, EF Core just guesses.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- Users table rules ----
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(256);
            entity.Property(u => u.PasswordHash).IsRequired();

            // UNIQUE INDEX: the database itself will reject a second account
            // with the same email, even if our code had a bug.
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
            // Much easier to read when you look at the table in SQL Server.
            entity.Property(a => a.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            // RELATIONSHIP: one User has many JobApplications.
            // OnDelete Cascade = if a user is deleted, their applications are deleted too.
            entity.HasOne(a => a.User)
                  .WithMany(u => u.Applications)
                  .HasForeignKey(a => a.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // INDEX: makes "show me this user's applications" queries fast.
            entity.HasIndex(a => a.UserId);
        });
    }
}