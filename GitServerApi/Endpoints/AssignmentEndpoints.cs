using GitServerApi.Contracts;
using GitServerApplication.Contracts;
using GitServerApplication.Exceptions;
using GitServerApplication.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GitServerApi.Endpoints;

/// <summary>Maps assignment-related API endpoints.</summary>
public static class AssignmentEndpoints
{
    /// <summary>Maps assignment creation routes.</summary>
    public static WebApplication MapAssignmentEndpoints(this WebApplication app)
    {
        app.MapGet("/api/assignments", GetActiveAsync)
            .WithName("GetActiveAssignments")
            .WithSummary("Get active assignments")
            .WithDescription("Returns all assignments whose due date has not passed, ordered by due date ascending and then by assignment ID.")
            .Produces<AssignmentResponse[]>(StatusCodes.Status200OK);

        app.MapGet("/api/assignments/{assignmentId:guid}", GetByIdAsync)
            .WithName("GetAssignmentById")
            .WithSummary("Get an assignment")
            .WithDescription("Returns an assignment by its identifier.")
            .Produces<AssignmentResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        app.MapPost("/api/assignments", CreateAsync)
            .WithName("CreateAssignment")
            .WithSummary("Create an assignment")
            .WithDescription("Creates and persists an assignment for students to complete.")
            .Produces<AssignmentResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<Ok<AssignmentResponse[]>> GetActiveAsync(
        IAssignmentService assignmentService,
        CancellationToken cancellationToken)
    {
        var assignments = await assignmentService.GetActiveAsync(cancellationToken);
        var response = assignments
            .Select(assignment => new AssignmentResponse(
                assignment.AssignmentId,
                assignment.Name,
                assignment.Description,
                assignment.DueDate))
            .ToArray();

        return TypedResults.Ok(response);
    }

    private static async Task<Results<Ok<AssignmentResponse>, NotFound>> GetByIdAsync(
        Guid assignmentId,
        IAssignmentService assignmentService,
        CancellationToken cancellationToken)
    {
        var assignment = await assignmentService.GetByIdAsync(assignmentId, cancellationToken);
        if (assignment is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(new AssignmentResponse(
            assignment.AssignmentId,
            assignment.Name,
            assignment.Description,
            assignment.DueDate));
    }

    private static async Task<Results<
        Created<AssignmentResponse>,
        ValidationProblem,
        Conflict<ProblemDetails>>> CreateAsync(
        CreateAssignmentRequest request,
        IAssignmentService assignmentService,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        if (request.DueDate is not { } dueDate)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.DueDate)] = ["Due date is required."]
            });
        }

        try
        {
            var createdAssignment = await assignmentService.CreateAsync(
                new CreateAssignmentCommand(request.Name, request.Description, dueDate),
                cancellationToken);

            logger.LogInformation("Created assignment {AssignmentId}", createdAssignment.AssignmentId);

            var response = new AssignmentResponse(
                createdAssignment.AssignmentId,
                createdAssignment.Name,
                createdAssignment.Description,
                createdAssignment.DueDate);

            return TypedResults.Created($"/api/assignments/{createdAssignment.AssignmentId}", response);
        }
        catch (DuplicateAssignmentNameException)
        {
            logger.LogInformation("Rejected assignment creation with a duplicate name");

            return TypedResults.Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Assignment name already exists",
                Detail = "An assignment with this name already exists."
            });
        }
    }
}
