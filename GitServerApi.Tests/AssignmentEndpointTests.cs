using System.Net;
using System.Net.Http.Json;
using GitServerApi.Contracts;
using GitServerApplication.Contracts;
using GitServerApplication.Exceptions;
using GitServerApplication.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace GitServerApi.Tests;

public sealed class AssignmentEndpointTests
{
    [Fact]
    public async Task PostAssignment_ReturnsCreatedResourceAndLocation()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();
        var dueDate = DateTimeOffset.Parse("2026-12-18T17:00:00-05:00");

        using var response = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            description = "Review progress and record improvement actions.",
            dueDate
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var assignment = await response.Content.ReadFromJsonAsync<AssignmentResponse>();
        Assert.NotNull(assignment);
        Assert.Equal("Sprint Retrospective", assignment.Name);
        Assert.Equal("Review progress and record improvement actions.", assignment.Description);
        Assert.Equal(dueDate, assignment.DueDate);
        Assert.Equal(TimeSpan.Zero, assignment.DueDate.Offset);
        Assert.Equal($"/api/assignments/{assignment.AssignmentId}", response.Headers.Location?.OriginalString);
        Assert.Equal(assignment.AssignmentId, assignmentService.CreatedAssignmentId);

        var location = response.Headers.Location;
        Assert.NotNull(location);
        using var getResponse = await client.GetAsync(location);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var retrievedAssignment = await getResponse.Content.ReadFromJsonAsync<AssignmentResponse>();
        Assert.Equal(assignment, retrievedAssignment);
    }

    [Fact]
    public async Task GetActiveAssignments_ReturnsAssignmentDetailsInServiceOrder()
    {
        var dueDate = DateTimeOffset.Parse("2026-12-18T17:00:00+00:00");
        var assignments = new[]
        {
            new CreatedAssignment(
                Guid.NewGuid(),
                "Available first",
                "Due first.",
                dueDate),
            new CreatedAssignment(
                Guid.NewGuid(),
                "Available next",
                "Due next.",
                dueDate.AddDays(1))
        };
        using var factory = new TestApiFactory(
            new CapturingAssignmentService(availableAssignments: assignments));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/assignments");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var actual = await response.Content.ReadFromJsonAsync<AssignmentResponse[]>();
        Assert.NotNull(actual);
        Assert.Equal(
            assignments.Select(assignment => new AssignmentResponse(
                assignment.AssignmentId,
                assignment.Name,
                assignment.Description,
                assignment.DueDate)),
            actual);
    }

    [Fact]
    public async Task GetActiveAssignments_ReturnsEmptyArrayWhenNoneAreActive()
    {
        using var factory = new TestApiFactory(new CapturingAssignmentService());
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/assignments");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var actual = await response.Content.ReadFromJsonAsync<AssignmentResponse[]>();
        Assert.NotNull(actual);
        Assert.Empty(actual);
    }

    [Fact]
    public async Task PostAssignment_ReturnsConflictForDuplicateNormalizedName()
    {
        var assignmentService = new CapturingAssignmentService(duplicateName: true);
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = " sprint retrospective ",
            description = "Review progress and record improvement actions.",
            dueDate = "2026-12-18T17:00:00-05:00"
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal("Assignment name already exists", problem.Title);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsWhitespaceOnlyName()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = " \t ",
            description = "A description",
            dueDate = DateTimeOffset.Parse("2026-12-18T17:00:00-05:00")
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsWhitespaceOnlyDescription()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            description = " \t ",
            dueDate = "2026-12-18T17:00:00-05:00"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsInvalidDueDate()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            description = "Review progress and record improvement actions.",
            dueDate = "not-a-date"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsInvalidCalendarDate()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var invalidDateResponse = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            description = "Review progress and record improvement actions.",
            dueDate = "2026-02-30T17:00:00-05:00"
        });
        using var invalidOffsetResponse = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            description = "Review progress and record improvement actions.",
            dueDate = "2026-12-18T17:00:00+15:00"
        });

        Assert.Equal(HttpStatusCode.BadRequest, invalidDateResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalidOffsetResponse.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsDueDateWithoutExplicitOffset()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            description = "Review progress and record improvement actions.",
            dueDate = "2026-12-18T17:00:00"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsNonStringDueDate()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            description = "Review progress and record improvement actions.",
            dueDate = 42
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsMissingDueDate()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            description = "Review progress and record improvement actions."
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsMissingRequiredText()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var missingNameResponse = await client.PostAsJsonAsync("/api/assignments", new
        {
            description = "Review progress and record improvement actions.",
            dueDate = "2026-12-18T17:00:00-05:00"
        });
        using var missingDescriptionResponse = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            dueDate = "2026-12-18T17:00:00-05:00"
        });

        Assert.Equal(HttpStatusCode.BadRequest, missingNameResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, missingDescriptionResponse.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsEmptyRequiredText()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();

        using var emptyNameResponse = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = string.Empty,
            description = "Review progress and record improvement actions.",
            dueDate = "2026-12-18T17:00:00-05:00"
        });
        using var emptyDescriptionResponse = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "Sprint Retrospective",
            description = string.Empty,
            dueDate = "2026-12-18T17:00:00-05:00"
        });

        Assert.Equal(HttpStatusCode.BadRequest, emptyNameResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, emptyDescriptionResponse.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task PostAssignment_RejectsTextBeyondConfiguredMaximumLengths()
    {
        var assignmentService = new CapturingAssignmentService();
        using var factory = new TestApiFactory(assignmentService);
        using var client = factory.CreateClient();
        var dueDate = "2026-12-18T17:00:00-05:00";

        using var longNameResponse = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = new string('n', GitServerDomain.Entities.Assignment.NameMaxLength + 1),
            description = "A description",
            dueDate
        });
        using var longDescriptionResponse = await client.PostAsJsonAsync("/api/assignments", new
        {
            name = "A name",
            description = new string('d', GitServerDomain.Entities.Assignment.DescriptionMaxLength + 1),
            dueDate
        });

        Assert.Equal(HttpStatusCode.BadRequest, longNameResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, longDescriptionResponse.StatusCode);
        Assert.Null(assignmentService.CreatedAssignmentId);
    }

    [Fact]
    public async Task GetAssignment_UsesGuidRouteConstraintAndReturnsNotFoundForUnknownId()
    {
        using var factory = new TestApiFactory(new CapturingAssignmentService());
        using var client = factory.CreateClient();

        using var invalidIdResponse = await client.GetAsync("/api/assignments/not-a-guid");
        using var missingAssignmentResponse = await client.GetAsync($"/api/assignments/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, invalidIdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingAssignmentResponse.StatusCode);
    }

    [Fact]
    public async Task OpenApiDocument_IncludesAssignmentCreationRoute()
    {
        using var factory = new TestApiFactory(new CapturingAssignmentService());
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/openapi/v1.json");

        response.EnsureSuccessStatusCode();
        var document = await response.Content.ReadAsStringAsync();
        Assert.Contains("/api/assignments", document);
        Assert.Contains("CreateAssignment", document);
        Assert.Contains("GetActiveAssignments", document);
    }

    [Fact]
    public async Task WeatherForecast_RetainsExistingEndpointBehavior()
    {
        using var factory = new TestApiFactory(new CapturingAssignmentService());
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/weatherforecast");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var forecasts = await response.Content.ReadFromJsonAsync<WeatherForecastResponse[]>();
        Assert.NotNull(forecasts);
        Assert.Equal(5, forecasts.Length);
        Assert.All(forecasts, forecast => Assert.Equal(32 + (int)(forecast.TemperatureC / 0.5556), forecast.TemperatureF));
    }

    private sealed class TestApiFactory(CapturingAssignmentService assignmentService)
        : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(Environments.Development);
            builder.UseSetting(
                "ConnectionStrings:GitServerDb",
                "Host=localhost;Database=GitServerTeam4Tests;Username=postgres");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IAssignmentService>();
                services.AddSingleton<IAssignmentService>(assignmentService);
            });
        }
    }

    private sealed class CapturingAssignmentService(
        bool duplicateName = false,
        IReadOnlyList<CreatedAssignment>? availableAssignments = null) : IAssignmentService
    {
        private readonly IReadOnlyList<CreatedAssignment> configuredActiveAssignments =
            availableAssignments ?? Array.Empty<CreatedAssignment>();

        public CreatedAssignment? Assignment { get; private set; }

        public Guid? CreatedAssignmentId => Assignment?.AssignmentId;

        public Task<CreatedAssignment> CreateAsync(
            CreateAssignmentCommand command,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (duplicateName)
            {
                throw new DuplicateAssignmentNameException();
            }

            var assignment = new CreatedAssignment(
                Guid.NewGuid(),
                command.Name,
                command.Description,
                command.DueDate.ToUniversalTime());
            Assignment = assignment;

            return Task.FromResult(assignment);
        }

        public Task<CreatedAssignment?> GetByIdAsync(
            Guid assignmentId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(
                Assignment?.AssignmentId == assignmentId ? Assignment : null);
        }

        public Task<IReadOnlyList<CreatedAssignment>> GetActiveAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(configuredActiveAssignments);
        }
    }

    private sealed record WeatherForecastResponse(DateOnly Date, int TemperatureC, string? Summary, int TemperatureF);
}
