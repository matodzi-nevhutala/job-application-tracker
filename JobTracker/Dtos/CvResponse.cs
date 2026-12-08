namespace JobTracker.Dtos;

// What the API SENDS BACK when you ask for your CV.
// CvText is null when the user hasn't saved a CV yet.
public class CvResponse
{
    public string? CvText { get; set; }
}