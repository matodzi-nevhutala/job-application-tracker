namespace JobTracker.Dtos;

// STEP 15 - THE SHAPE OF AN AI ANALYSIS
// This is the structured result every AI service must give us. Because the shape is fixed,
// the frontend can show it nicely, and our code can CHECK it before trusting it.
public class AnalysisResult
{
    // How well the CV matches the job, 0 to 100.
    public int MatchScore { get; set; }

    // Skills the job asks for that ARE in the CV.
    public List<string> MatchedSkills { get; set; } = new();

    // Skills the job asks for that are NOT in the CV.
    public List<string> MissingSkills { get; set; } = new();

    // CV bullet points rewritten to suit this job, each with proof from the real CV.
    public List<TailoredBullet> TailoredBullets { get; set; } = new();

    public string CoverLetter { get; set; } = string.Empty;

    public List<string> InterviewQuestions { get; set; } = new();
}

// One suggested CV bullet point.
public class TailoredBullet
{
    // The suggested wording.
    public string Text { get; set; } = string.Empty;

    // The line from the user's REAL CV that this bullet is based on.
    // This is the anti-hallucination rule: no evidence, no trust.
    public string EvidenceFromCv { get; set; } = string.Empty;

    // Set by OUR code (never by the AI): true only if EvidenceFromCv really appears in the CV.
    public bool EvidenceVerified { get; set; }
}