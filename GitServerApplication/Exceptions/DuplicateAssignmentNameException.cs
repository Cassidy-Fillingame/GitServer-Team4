namespace GitServerApplication.Exceptions;

/// <summary>Indicates that an assignment with the same normalized name already exists.</summary>
public sealed class DuplicateAssignmentNameException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="DuplicateAssignmentNameException"/> class.</summary>
    public DuplicateAssignmentNameException()
        : base("An assignment with this name already exists.")
    {
    }

    /// <summary>Initializes a new instance with the persistence exception that caused the conflict.</summary>
    /// <param name="innerException">The database exception raised by the unique constraint.</param>
    public DuplicateAssignmentNameException(Exception innerException)
        : base("An assignment with this name already exists.", innerException)
    {
    }
}
