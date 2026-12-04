namespace AssignmentSubmissions.Domain.Entities;

/// <summary>
/// A student who may submit assignment work.
/// </summary>
public sealed class Student
{
    private Student()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Creates a student.
    /// </summary>
    /// <param name="studentId">The student identifier.</param>
    /// <param name="name">The student's display name.</param>
    public Student(Guid studentId, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        StudentId = studentId;
        Name = name;
    }

    /// <summary>
    /// Gets the student identifier.
    /// </summary>
    public Guid StudentId { get; private set; }

    /// <summary>
    /// Gets the student's display name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets submissions made by this student.
    /// </summary>
    public ICollection<Submission> Submissions { get; private set; } = new List<Submission>();
}
