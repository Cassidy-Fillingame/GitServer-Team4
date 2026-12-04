namespace GitServerApi;

public class SubmitAssignmentRequest
{
    public int StudentId { get; set; }

    public int AssignmentId { get; set; }

    public string RepositoryUrl { get; set; } = string.Empty;

    public DateTime DueDate { get; set; }
}