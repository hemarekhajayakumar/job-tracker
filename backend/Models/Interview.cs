namespace JobTracker.Api.Models;

public enum InterviewRound
{
    Technical,
    HR,
    Managerial,
    Final
}

public enum InterviewStatus
{
    Pending,
    Completed,
    Cancelled,
    Passed,
    Failed
}

// The round of interviews for a job application. Each row in the Interviews table is one interview.
public class Interview
{
    public int Id { get; set;}
    public InterviewRound Round  { get; set;} = InterviewRound.Technical;
    public DateTime ScheduledAt { get; set;} = DateTime.UtcNow;
    public string? Notes { get; set;} = "";
    public InterviewStatus Status { get; set;} = InterviewStatus.Pending;
    public int JobApplicationId { get; set;} // Foreign key to the JobApplications table
    public JobApplication? JobApplication { get; set;} // Navigation property to the related JobApplication

}