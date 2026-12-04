namespace GitServerDomain;

public class Submission
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int AssignmentId { get; set; }

    public string RepositoryUrl { get; set; } = string.Empty;

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public DateTime DueDate { get; set; }

    public bool IsLate => SubmittedAt > DueDate;
}