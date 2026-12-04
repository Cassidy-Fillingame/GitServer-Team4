using AssignmentSubmissions.Contracts;
using AssignmentSubmissions.Application.Services;
using AssignmentSubmissions.Domain.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace AssignmentSubmissions.Api.Endpoints;

/// <summary>
/// Registers instructor submission endpoints.
/// </summary>
public static class SubmissionEndpoints
{
    /// <summary>
    /// Maps the endpoint that retrieves submissions for an assignment.
    /// </summary>
    /// <param name="endpoints">The application's endpoint route builder.</param>
    /// <returns>The endpoint route builder.</returns>
    public static IEndpointRouteBuilder MapSubmissionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/assignments", GetAssignments)
            .WithName("GetAssignments")
            .WithSummary("Retrieve assignments for the submission dropdown")
            .Produces<IReadOnlyList<AssignmentResponse>>()
            .RequireAuthorization("InstructorOnly");

        endpoints.MapGet("/api/submissions", GetSubmissions)
            .WithName("GetAssignmentSubmissions")
            .WithSummary("Retrieve all submissions for an assignment")
            .WithDescription("Returns each submission's identifier, student name, date, status, and content.")
            .Produces<IReadOnlyList<SubmissionResponse>>()
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization("InstructorOnly");

        endpoints.MapPost("/api/submissions/{submissionId:guid}/review", ReviewSubmission)
            .WithName("ReviewSubmission")
            .WithSummary("Mark a submission as reviewed")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization("InstructorOnly");

        endpoints.MapGet("/api/submissions/{submissionId:guid}/history", GetSubmissionHistory)
            .WithName("GetSubmissionHistory")
            .WithSummary("Retrieve chronological history for a submission")
            .Produces<IReadOnlyList<SubmissionHistoryResponse>>()
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization("InstructorOnly");

        return endpoints;
    }

    private static async Task<Ok<IReadOnlyList<AssignmentResponse>>> GetAssignments(
        ISubmissionRepository repository,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        var assignments = await repository.GetAssignmentsAsync(cancellationToken);
        var response = assignments
            .Select(assignment => new AssignmentResponse(assignment.AssignmentId, assignment.Title))
            .ToArray();

        logger.LogInformation("Retrieved {AssignmentCount} assignments", response.Length);
        return TypedResults.Ok<IReadOnlyList<AssignmentResponse>>(response);
    }

    private static async Task<Results<Ok<IReadOnlyList<SubmissionResponse>>, NotFound>> GetSubmissions(
        Guid assignmentId,
        ISubmissionRepository repository,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        if (!await repository.AssignmentExistsAsync(assignmentId, cancellationToken))
        {
            logger.LogWarning("Assignment {AssignmentId} was not found", assignmentId);
            return TypedResults.NotFound();
        }

        var submissions = await repository.GetByAssignmentAsync(assignmentId, cancellationToken);
        var response = submissions
            .Select(submission => new SubmissionResponse(
                submission.SubmissionId,
                submission.Student.Name,
                submission.SubmittedAtUtc,
                submission.Status.ToString(),
                submission.Content))
            .ToArray();

        logger.LogInformation(
            "Retrieved {SubmissionCount} submissions for assignment {AssignmentId}",
            response.Length,
            assignmentId);

        return TypedResults.Ok<IReadOnlyList<SubmissionResponse>>(response);
    }

    private static async Task<Results<NoContent, NotFound>> ReviewSubmission(
        Guid submissionId,
        ISubmissionReviewService reviewService,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        if (!await reviewService.MarkAsReviewedAsync(submissionId, cancellationToken))
        {
            logger.LogWarning("Submission {SubmissionId} was not found for review", submissionId);
            return TypedResults.NotFound();
        }

        logger.LogInformation("Submission {SubmissionId} was marked as reviewed", submissionId);
        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<IReadOnlyList<SubmissionHistoryResponse>>, NotFound>> GetSubmissionHistory(
        Guid submissionId,
        ISubmissionHistoryService historyService,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        var history = await historyService.GetHistoryAsync(submissionId, cancellationToken);
        if (history is null)
        {
            logger.LogWarning("Submission {SubmissionId} was not found when retrieving history", submissionId);
            return TypedResults.NotFound();
        }

        var response = history
            .Select(historyEvent => new SubmissionHistoryResponse(
                historyEvent.SubmissionHistoryEventId,
                historyEvent.EventType.ToString(),
                historyEvent.TimestampUtc,
                historyEvent.Description))
            .ToArray();

        logger.LogInformation(
            "Retrieved {HistoryEventCount} history events for submission {SubmissionId}",
            response.Length,
            submissionId);

        return TypedResults.Ok<IReadOnlyList<SubmissionHistoryResponse>>(response);
    }
}
