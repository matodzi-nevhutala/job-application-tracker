namespace JobTracker.Models;

// THE USER MODEL (updated: now stores the user's master CV text)
// One row in the "Users" table = one person who registered on the app.
public class User
{
    // EF Core treats a property named "Id" as the PRIMARY KEY automatically.
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    // Used to log in. We make it UNIQUE in AppDbContext so two people can't share one email.
    public string Email { get; set; } = string.Empty;

    // We NEVER store the real password. We store a one-way "hash" (made with BCrypt).
    public string PasswordHash { get; set; } = string.Empty;

    // NEW: the user's master CV as plain text. The AI feature will compare this
    // against a job advert. "?" = optional, because a new user has no CV yet.
    // With no length set, SQL Server stores it as nvarchar(max) (very large text).
    public string? MasterCvText { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // NAVIGATION PROPERTY: all the applications that belong to this user.
    public List<JobApplication> Applications { get; set; } = new();
}