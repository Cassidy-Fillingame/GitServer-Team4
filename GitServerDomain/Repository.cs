namespace GitServerDomain;

public class Repository
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int AssignmentId { get; set; }

    public string RepositoryUrl { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}