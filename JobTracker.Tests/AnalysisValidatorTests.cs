using JobTracker.Dtos;
using JobTracker.Services;
using Xunit;

namespace JobTracker.Tests;

// UNIT TESTS for the anti-hallucination check.
// A unit test runs ONE small piece of code with chosen input and checks the output.
// These prove the validator really does what we claim: nothing the AI says is trusted blindly.
public class AnalysisValidatorTests
{
    // A tiny fake CV to check evidence against.
    private const string Cv =
        "Built a REST API in ASP.NET Core with JWT login.\nWorked with SQL Server and Entity Framework.";

    [Theory]
    [InlineData(-20, 0)]   // too low  -> forced up to 0
    [InlineData(55, 55)]   // fine     -> unchanged
    [InlineData(250, 100)] // too high -> forced down to 100
    public void Score_is_clamped_between_0_and_100(int given, int expected)
    {
        var raw = new AnalysisResult { MatchScore = given };

        var result = AnalysisValidator.Sanitise(raw, Cv);

        Assert.Equal(expected, result.MatchScore);
    }

    [Fact]
    public void Evidence_that_exists_in_the_cv_is_verified()
    {
        var raw = new AnalysisResult
        {
            TailoredBullets =
            {
                new TailoredBullet
                {
                    Text = "Lead with your API work",
                    EvidenceFromCv = "Built a REST API in ASP.NET Core with JWT login."
                }
            }
        };

        var result = AnalysisValidator.Sanitise(raw, Cv);

        Assert.True(Assert.Single(result.TailoredBullets).EvidenceVerified);
    }

    [Fact]
    public void Evidence_that_is_invented_is_not_verified()
    {
        var raw = new AnalysisResult
        {
            TailoredBullets =
            {
                new TailoredBullet
                {
                    Text = "Mention your leadership",
                    EvidenceFromCv = "Led a team of 40 engineers at a big tech company."
                }
            }
        };

        var result = AnalysisValidator.Sanitise(raw, Cv);

        Assert.False(Assert.Single(result.TailoredBullets).EvidenceVerified);
    }

    [Fact]
    public void Evidence_still_matches_when_spacing_and_line_breaks_differ()
    {
        var raw = new AnalysisResult
        {
            TailoredBullets =
            {
                new TailoredBullet
                {
                    Text = "Highlight your database skills",
                    EvidenceFromCv = "Worked with SQL Server\n    and Entity   Framework."
                }
            }
        };

        var result = AnalysisValidator.Sanitise(raw, Cv);

        Assert.True(Assert.Single(result.TailoredBullets).EvidenceVerified);
    }

    [Fact]
    public void Bullets_with_no_text_are_dropped()
    {
        var raw = new AnalysisResult
        {
            TailoredBullets = { new TailoredBullet { Text = "   ", EvidenceFromCv = "anything" } }
        };

        var result = AnalysisValidator.Sanitise(raw, Cv);

        Assert.Empty(result.TailoredBullets);
    }

    [Fact]
    public void Lists_are_cleaned_of_duplicates_and_capped()
    {
        var raw = new AnalysisResult
        {
            MatchedSkills = new List<string> { "C#", "c#", " C# ", "", "SQL" },
            InterviewQuestions = Enumerable.Range(1, 30).Select(i => $"Question {i}").ToList()
        };

        var result = AnalysisValidator.Sanitise(raw, Cv);

        Assert.Equal(new[] { "C#", "SQL" }, result.MatchedSkills);
        Assert.Equal(10, result.InterviewQuestions.Count);
    }
}