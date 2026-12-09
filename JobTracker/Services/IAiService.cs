using JobTracker.Dtos;

namespace JobTracker.Services;

// STEP 16 - THE AI SERVICE (contract)
// The rest of the app only knows THIS interface, never a specific AI company.
// That means we can build and test everything with a FAKE AI now, and swap in a real one later
// by changing ONE line in Program.cs.

// What an AI service hands back: the analysis plus how many tokens it used.
// A "record" is a short way to write a small class that just holds values.
public record AiAnalysisOutput(AnalysisResult Result, string Provider, int InputTokens, int OutputTokens);

public interface IAiService
{
    Task<AiAnalysisOutput> AnalyseAsync(
        string candidateName,
        string cvText,
        string jobTitle,
        string companyName,
        string jobDescription,
        CancellationToken cancellationToken);
}