namespace JobTracker.Models;

// STEP 3 - THE USER MODEL
// One row in the "Users" table = one person who registered on the app.
public class User
{
    // EF Core treats a property named "Id" as the PRIMARY KEY automatically.
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    // Used to log in. We make it UNIQUE in AppDbContext so two people can't share one email.
    public string Email { get; set; } = string.Empty;

    // We NEVER store the real password. We store a one-way "hash" (made with BCrypt later).
    // Even if someone stole the database, they could not read the passwords.
    public string PasswordHash { get; set; } = string.Empty;

    // UtcNow = the current time in UTC. UTC avoids time-zone confusion in databases.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // NAVIGATION PROPERTY: all the applications that belong to this user.
    // This is the "one" side of a one-to-many relationship (one user, many applications).
    public List<JobApplication> Applications { get; set; } = new();
}