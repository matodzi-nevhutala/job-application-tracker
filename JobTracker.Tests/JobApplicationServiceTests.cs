using JobTracker.Data;
using JobTracker.Dtos;
using JobTracker.Models;
using JobTracker.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace JobTracker.Tests;

// TESTS FOR DATA PRIVACY: the most important promise of the app is that
// one user can never see or change another user's applications.
// These tests use an in-memory database, so they are fast and need no SQL Server.
public class JobApplicationServiceTests
{
    // A brand-new empty database for every test, so tests never affect each other.
    private static AppDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<JobApplication> AddJob(
        AppDbContext context,
        int userId,
        string company = "Acme",
        ApplicationStatus status = ApplicationStatus.Wishlist)
    {
        var job = new JobApplication
        {
            UserId = userId,
            CompanyName = company,
            JobTitle = "Developer",
            Status = status
        };
        context.JobApplications.Add(job);
        await context.SaveChangesAsync();
        return job;
    }

    [Fact]
    public async Task List_returns_only_the_callers_applications()
    {
        using var context = NewContext();
        await AddJob(context, userId: 1, company: "Mine");
        await AddJob(context, userId: 2, company: "Someone else's");
        var service = new JobApplicationService(context);

        var result = await service.GetAllAsync(userId: 1, status: null, search: null);

        Assert.Equal("Mine", Assert.Single(result).CompanyName);
    }

    [Fact]
    public async Task Getting_another_users_application_returns_nothing()
    {
        using var context = NewContext();
        var theirs = await AddJob(context, userId: 2);
        var service = new JobApplicationService(context);

        var result = await service.GetByIdAsync(userId: 1, id: theirs.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task Editing_another_users_application_fails_and_changes_nothing()
    {
        using var context = NewContext();
        var theirs = await AddJob(context, userId: 2, company: "Original");
        var service = new JobApplicationService(context);

        var updated = await service.UpdateAsync(
            userId: 1,
            id: theirs.Id,
            new UpdateApplicationRequest { CompanyName = "Hacked", JobTitle = "Hacked" });

        Assert.False(updated);
        Assert.Equal("Original", (await context.JobApplications.AsNoTracking().FirstAsync()).CompanyName);
    }

    [Fact]
    public async Task Deleting_another_users_application_fails_and_keeps_it()
    {
        using var context = NewContext();
        var theirs = await AddJob(context, userId: 2);
        var service = new JobApplicationService(context);

        var deleted = await service.DeleteAsync(userId: 1, id: theirs.Id);

        Assert.False(deleted);
        Assert.Equal(1, await context.JobApplications.CountAsync());
    }

    [Fact]
    public async Task Moving_to_Applied_records_the_date_once()
    {
        using var context = NewContext();
        var job = await AddJob(context, userId: 1);
        var service = new JobApplicationService(context);

        await service.UpdateStatusAsync(1, job.Id, ApplicationStatus.Applied);
        var firstDate = (await context.JobApplications.AsNoTracking().FirstAsync()).DateApplied;

        await service.UpdateStatusAsync(1, job.Id, ApplicationStatus.Interview);
        await service.UpdateStatusAsync(1, job.Id, ApplicationStatus.Applied);
        var laterDate = (await context.JobApplications.AsNoTracking().FirstAsync()).DateApplied;

        Assert.NotNull(firstDate);
        Assert.Equal(firstDate, laterDate); // moving back to Applied must not overwrite the date
    }

    [Fact]
    public async Task List_includes_the_match_score_only_for_analysed_jobs()
    {
        using var context = NewContext();
        var analysed = await AddJob(context, userId: 1, company: "Analysed");
        await AddJob(context, userId: 1, company: "Not analysed");
        context.ApplicationAnalyses.Add(new ApplicationAnalysis
        {
            JobApplicationId = analysed.Id,
            MatchScore = 80,
            ResultJson = "{}",
            Provider = "Fake"
        });
        await context.SaveChangesAsync();
        var service = new JobApplicationService(context);

        var result = await service.GetAllAsync(1, null, null);

        Assert.Equal(80, result.Single(r => r.CompanyName == "Analysed").MatchScore);
        Assert.Null(result.Single(r => r.CompanyName == "Not analysed").MatchScore);
    }
}