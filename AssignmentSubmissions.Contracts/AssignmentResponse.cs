namespace AssignmentSubmissions.Contracts;

/// <summary>
/// An assignment option returned for submission review.
/// </summary>
/// <param name="AssignmentId">The assignment identifier.</param>
/// <param name="Title">The assignment title.</param>
public sealed record AssignmentResponse(Guid AssignmentId, string Title);
