namespace JobTracker.Dtos;

// What the API SENDS BACK for an analysis.
public class AnalysisResponse
{
    public int ApplicationId { get; set; }
    public AnalysisResult Result { get; set; } = new();

    // "Fake" now. Lets the frontend say "demo AI" so nobody mistakes sample output for real AI.
    public string Provider { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}