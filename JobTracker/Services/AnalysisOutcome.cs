using JobTracker.Dtos;

namespace JobTracker.Services;

// The possible results of asking for an analysis.
// A service can't return "400" or "404" itself (that's the controller's job),
// so it returns one of these labels and the controller turns it into the right HTTP answer.
public enum AnalysisStatus
{
    Ok,
    NotFound,               // no such application, or it belongs to someone else
    MissingCv,              // the user hasn't saved a CV yet
    MissingJobDescription   // the application has no job ad text
}

public class AnalysisOutcome
{
    public AnalysisStatus Status { get; init; }
    public AnalysisResponse? Response { get; init; }
}