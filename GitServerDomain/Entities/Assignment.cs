namespace GitServerDomain.Entities;

/// <summary>Represents an assignment that students can complete.</summary>
public sealed class Assignment
{
    /// <summary>The maximum permitted length of an assignment name.</summary>
    public const int NameMaxLength = 200;

    /// <summary>The maximum permitted length of an assignment description.</summary>
    public const int DescriptionMaxLength = 4000;

    private Assignment()
    {
    }

    private Assignment(Guid assignmentId, string name, string description, DateTimeOffset dueDate)
    {
        AssignmentId = assignmentId;
        Name = name;
        NormalizedName = name.Trim().ToUpperInvariant();
        Description = description;
        DueDate = dueDate;
    }

    /// <summary>Gets the assignment identifier.</summary>
    public Guid AssignmentId { get; private set; }

    /// <summary>Gets the assignment name.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Gets the trimmed, case-normalized name used to enforce uniqueness.</summary>
    public string NormalizedName { get; private set; } = string.Empty;

    /// <summary>Gets the assignment description.</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Gets the assignment due date and time normalized to UTC.</summary>
    public DateTimeOffset DueDate { get; private set; }

    /// <summary>Creates an assignment after enforcing its domain invariants.</summary>
    /// <exception cref="ArgumentException">A required field is blank or exceeds its maximum length.</exception>
    public static Assignment Create(string name, string description, DateTimeOffset dueDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        if (name.Length > NameMaxLength)
        {
            throw new ArgumentException($"Name cannot exceed {NameMaxLength} characters.", nameof(name));
        }

        if (description.Length > DescriptionMaxLength)
        {
            throw new ArgumentException(
                $"Description cannot exceed {DescriptionMaxLength} characters.",
                nameof(description));
        }

        return new Assignment(Guid.NewGuid(), name, description, dueDate.ToUniversalTime());
    }
}
