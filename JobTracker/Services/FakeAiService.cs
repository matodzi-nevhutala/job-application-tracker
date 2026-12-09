using System.Text.RegularExpressions;
using JobTracker.Dtos;

namespace JobTracker.Services;

// STEP 16 - THE FAKE AI
// A "demo mode" AI that needs no key and costs nothing. It does NOT understand language.
// It just looks for well-known skill words in the job ad and in your CV.
// Good for: building the screens, automated tests, and a safe public demo.
public class FakeAiService : IAiService
{
    // The skills this demo AI knows how to spot.
    private static readonly string[] KnownSkills =
    {
        "C#", ".NET", "ASP.NET", "SQL", "SQL Server", "Entity Framework", "React", "TypeScript",
        "JavaScript", "HTML", "CSS", "Python", "Java", "C++", "Docker", "Git", "GitHub", "Azure",
        "REST", "Agile", "Scrum", "Unit testing", "Linux", "Node.js", "MongoDB", "PostgreSQL", "MySQL"
    };

    public Task<AiAnalysisOutput> AnalyseAsync(
        string candidateName,
        string cvText,
        string jobTitle,
        string companyName,
        string jobDescription,
        CancellationToken cancellationToken)
    {
        // 1. Which known skills does the job ask for, and which of those are in the CV?
        var wanted = KnownSkills.Where(skill => Mentions(jobDescription, skill)).ToList();
        var matched = wanted.Where(skill => Mentions(cvText, skill)).ToList();
        var missing = wanted.Except(matched).ToList();

        // 2. Score = the share of wanted skills that the CV covers. No known skills = a neutral 50.
        var score = wanted.Count == 0 ? 50 : (int)Math.Round(100.0 * matched.Count / wanted.Count);

        // 3. The CV's own lines, with bullet symbols removed. Every suggestion will point at one of these.
        var cvLines = cvText
            .Split('\n')
            .Select(line => line.Trim().TrimStart('-', '*', '•', ' '))
            .Where(line => line.Length >= 15)
            .ToList();

        // 4. For up to four matched skills, find a CV line that proves it and suggest leading with it.
        var bullets = new List<TailoredBullet>();
        foreach (var skill in matched)
        {
            if (bullets.Count >= 4) break;

            var line = cvLines.FirstOrDefault(l => Mentions(l, skill));
            if (line is null || bullets.Any(b => b.EvidenceFromCv == line)) continue;

            bullets.Add(new TailoredBullet
            {
                Text = $"Lead with your {skill} experience: {line}",
                EvidenceFromCv = line
            });
        }

        // 5. A template cover letter. A real AI would write this properly.
        var skillsSentence = matched.Count > 0
            ? $"The role calls for {string.Join(", ", matched.Take(5))}, which are skills I have worked with."
            : "I am keen to grow my skills in this role.";

        var exampleSentence = bullets.Count > 0
            ? $"For example: {bullets[0].EvidenceFromCv}"
            : string.Empty;

        var coverLetter = string.Join(Environment.NewLine + Environment.NewLine, new[]
        {
            "[Sample text from the built-in demo AI. Connect a real AI service for properly written letters.]",
            "Dear Hiring Manager,",
            $"I am excited to apply for the {jobTitle} position at {companyName}. {skillsSentence}",
            exampleSentence,
            "I would welcome the chance to discuss how I can contribute to your team.",
            $"Kind regards,{Environment.NewLine}{candidateName}"
        }.Where(part => !string.IsNullOrWhiteSpace(part)));

        // 6. Interview questions built from the matched and missing skills.
        var questions = new List<string>();
        questions.AddRange(matched.Take(3).Select(s => $"Tell me about a project where you used {s}."));
        questions.AddRange(missing.Take(2).Select(s =>
            $"This role uses {s}, which is not on your CV. How would you get up to speed quickly?"));
        questions.Add("Describe a time you worked in a team to solve a difficult problem.");
        questions.Add($"Why do you want to work at {companyName}?");

        var result = new AnalysisResult
        {
            MatchScore = score,
            MatchedSkills = matched,
            MissingSkills = missing,
            TailoredBullets = bullets,
            CoverLetter = coverLetter,
            InterviewQuestions = questions
        };

        // "Fake" provider, and 0 tokens because nothing was sent to a paid service.
        return Task.FromResult(new AiAnalysisOutput(result, "Fake", 0, 0));
    }

    // Does this text mention the skill as a WHOLE word?
    // Plain "Contains" would think "Java" appears inside "JavaScript". This pattern says:
    // the characters before and after must NOT be letters or digits.
    private static bool Mentions(string text, string skill)
    {
        var pattern = $@"(?<![A-Za-z0-9]){Regex.Escape(skill)}(?![A-Za-z0-9])";
        return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase);
    }
}