using JobTracker.Services;
using Xunit;

namespace JobTracker.Tests;

// UNIT TESTS for the demo AI. They check the skill matching and the score maths.
public class FakeAiServiceTests
{
    // A small helper so each test is one short line.
    private static Task<AiAnalysisOutput> Analyse(string cv, string job) =>
        new FakeAiService().AnalyseAsync("Test Person", cv, "Developer", "Acme", job, CancellationToken.None);

    [Fact]
    public async Task Skills_in_both_the_cv_and_the_job_are_matched()
    {
        var output = await Analyse("I use C# and SQL Server every day.", "We need C# and SQL.");

        Assert.Contains("C#", output.Result.MatchedSkills);
        Assert.Contains("SQL", output.Result.MatchedSkills);
        Assert.Empty(output.Result.MissingSkills);
    }

    [Fact]
    public async Task Skills_only_in_the_job_are_missing()
    {
        var output = await Analyse("I know C#.", "Needs C#, Docker and Azure.");

        Assert.Equal(new[] { "C#" }, output.Result.MatchedSkills);
        Assert.Equal(new[] { "Docker", "Azure" }, output.Result.MissingSkills);
    }

    [Fact]
    public async Task Java_is_not_matched_inside_the_word_JavaScript()
    {
        var output = await Analyse("I write JavaScript every day.", "Looking for a Java developer.");

        Assert.Contains("Java", output.Result.MissingSkills);
        Assert.DoesNotContain("Java", output.Result.MatchedSkills);
    }

    [Fact]
    public async Task Score_is_the_share_of_wanted_skills_found_in_the_cv()
    {
        // The job wants 4 skills and the CV has 2 of them, so 2 / 4 = 50%.
        var output = await Analyse("I use C# and SQL.", "C#, SQL, Docker and Azure experience.");

        Assert.Equal(50, output.Result.MatchScore);
    }

    [Fact]
    public async Task Every_suggested_bullet_passes_the_validator()
    {
        var cv = "Example Candidate\n- Built a REST API in ASP.NET Core with SQL Server\n- Created a React front end for the project";

        var output = await Analyse(cv, "We need REST, SQL and React skills.");
        var checkedResult = AnalysisValidator.Sanitise(output.Result, cv);

        Assert.NotEmpty(checkedResult.TailoredBullets);
        Assert.All(checkedResult.TailoredBullets, bullet => Assert.True(bullet.EvidenceVerified));
    }
}