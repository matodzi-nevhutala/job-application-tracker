namespace JobTracker.Models;

// STEP 3 - THE JOB APPLICATION MODEL
// One row in the "JobApplications" table = one job you are tracking.
public class JobApplication
{
    public int Id { get; set; }

    // FOREIGN KEY: which user owns this application. This is how we make sure
    // each person only ever sees THEIR OWN applications.
    public int UserId { get; set; }

    // NAVIGATION PROPERTY: the User object this belongs to (the "many" side).
    // "?" means it may be null until EF Core loads it.
    public User? User { get; set; }

    // Required text fields (the database will refuse to save them as null).
    public string CompanyName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;

    // The "?" after string means OPTIONAL: it is allowed to be null (left empty).
    public string? JobUrl { get; set; }
    public string? Location { get; set; }
    public string? SalaryRange { get; set; }

    // The full job advert text. The AI feature will read this later to tailor
    // your CV and cover letter.
    public string? JobDescription { get; set; }

    public string? Notes { get; set; }

    // New applications start in the Wishlist column.
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Wishlist;

    // "DateTime?" = optional date. You might add a job to your wishlist before applying.
    public DateTime? DateApplied { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}