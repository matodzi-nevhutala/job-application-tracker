namespace JobTracker.Models;

// STEP 14 - THE ANALYSIS MODEL
// One row = the saved AI analysis for ONE job application.
// We save it so reopening a card shows the result instantly, without paying the AI twice.
public class ApplicationAnalysis
{
    public int Id { get; set; }

    // FOREIGN KEY: which application this analysis belongs to.
    public int JobApplicationId { get; set; }
    public JobApplication? JobApplication { get; set; }

    // The score on its own column, so we can sort and show it on cards later
    // without opening the big JSON text.
    public int MatchScore { get; set; }

    // The whole result (skills, bullets, cover letter, questions) saved as JSON text.
    // Storing it as one block keeps the table simple.
    public string ResultJson { get; set; } = string.Empty;

    // Which AI produced it: "Fake" for now, the real provider's name later.
    public string Provider { get; set; } = string.Empty;

    // Token counts: AI services charge by the token (roughly "pieces of words").
    // We keep them so we can track cost.
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}