using System.Text.RegularExpressions;
using JobTracker.Dtos;

namespace JobTracker.Services;

// STEP 17 - THE VALIDATOR (the anti-hallucination check)
// NEVER trust AI output blindly. Whatever an AI service returns, it passes through here first:
//   - the score is forced into 0..100
//   - lists are cleaned and capped so a runaway AI can't flood the database
//   - every suggested bullet is CHECKED: does its "evidence" line really exist in the user's CV?
// The AI cannot mark its own homework: "EvidenceVerified" is set here, by our code.
public static class AnalysisValidator
{
    public static AnalysisResult Sanitise(AnalysisResult raw, string cvText)
    {
        var normalisedCv = Normalise(cvText);

        var result = new AnalysisResult
        {
            MatchScore = Math.Clamp(raw.MatchScore, 0, 100),
            MatchedSkills = CleanList(raw.MatchedSkills, 20),
            MissingSkills = CleanList(raw.MissingSkills, 20),
            InterviewQuestions = CleanList(raw.InterviewQuestions, 10),
            CoverLetter = Truncate((raw.CoverLetter ?? string.Empty).Trim(), 4000)
        };

        foreach (var bullet in (raw.TailoredBullets ?? new()).Take(8))
        {
            if (string.IsNullOrWhiteSpace(bullet.Text)) continue;

            var evidence = Normalise(bullet.EvidenceFromCv);

            result.TailoredBullets.Add(new TailoredBullet
            {
                Text = Truncate(bullet.Text.Trim(), 500),
                EvidenceFromCv = Truncate((bullet.EvidenceFromCv ?? string.Empty).Trim(), 500),
                // The proof check: is the quoted evidence really somewhere in the CV?
                EvidenceVerified = evidence.Length > 0
                    && normalisedCv.Contains(evidence, StringComparison.OrdinalIgnoreCase)
            });
        }

        return result;
    }

    // Collapse all spaces, tabs and line breaks into single spaces,
    // so a quote still matches even if the line breaks differ.
    private static string Normalise(string? text) =>
        Regex.Replace(text ?? string.Empty, @"\s+", " ").Trim();

    private static List<string> CleanList(List<string>? items, int max) =>
        (items ?? new())
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(max)
            .ToList();

    private static string Truncate(string text, int maxLength) =>
        text.Length <= maxLength ? text : text[..maxLength];
}