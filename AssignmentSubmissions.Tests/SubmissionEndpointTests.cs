using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using AssignmentSubmissions.Contracts;
using AssignmentSubmissions.Domain.Entities;
using AssignmentSubmissions.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AssignmentSubmissions.Tests;

public sealed class SubmissionEndpointTests : IClassFixture<SubmissionApiFactory>
{
    private readonly SubmissionApiFactory factory;
    private readonly HttpClient client;

    public SubmissionEndpointTests(SubmissionApiFactory factory)
    {
        this.factory = factory;
        client = factory.CreateClient();
    }

    [Fact]
    public async Task GetSubmissions_ReturnsSubmissionDetailsForInstructor()
    {
        var assignmentId = Guid.NewGuid();
        var student = new Student(Guid.NewGuid(), "Ada Student");
        await SeedAsync(
            new Assignment(assignmentId, "Algorithms"),
            student,
            new Submission(Guid.NewGuid(), assignmentId, student.StudentId, "My solution", SubmissionStatus.Submitted, DateTimeOffset.UtcNow));
        client.DefaultRequestHeaders.Add("X-Test-Role", "Instructor");

        var response = await client.GetAsync($"/api/submissions?assignmentId={assignmentId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var submissions = await response.Content.ReadFromJsonAsync<SubmissionResponse[]>();
        var submission = Assert.Single(submissions!);
        Assert.Equal("Ada Student", submission.StudentName);
        Assert.Equal("Submitted", submission.Status);
        Assert.Equal("My solution", submission.Content);
    }

    [Fact]
    public async Task GetSubmissions_ReturnsNotFoundForUnknownAssignment()
    {
        client.DefaultRequestHeaders.Add("X-Test-Role", "Instructor");

        var response = await client.GetAsync($"/api/submissions?assignmentId={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetSubmissions_RejectsAuthenticatedNonInstructor()
    {
        client.DefaultRequestHeaders.Add("X-Test-Role", "Student");

        var response = await client.GetAsync($"/api/submissions?assignmentId={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetSubmissions_RejectsUnauthenticatedRequest()
    {
        var response = await client.GetAsync($"/api/submissions?assignmentId={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ReviewSubmission_PersistsReviewedStatusAndIsIdempotent()
    {
        var assignmentId = Guid.NewGuid();
        var submissionId = Guid.NewGuid();
        var student = new Student(Guid.NewGuid(), "Ada Student");
        await SeedAsync(
            new Assignment(assignmentId, "Algorithms"),
            student,
            new Submission(submissionId, assignmentId, student.StudentId, "My solution", SubmissionStatus.Submitted, DateTimeOffset.UtcNow));
        client.DefaultRequestHeaders.Add("X-Test-Role", "Instructor");

        var firstReview = await client.PostAsync($"/api/submissions/{submissionId}/review", content: null);
        var repeatedReview = await client.PostAsync($"/api/submissions/{submissionId}/review", content: null);
        var listResponse = await client.GetAsync($"/api/submissions?assignmentId={assignmentId}");
        var historyResponse = await client.GetAsync($"/api/submissions/{submissionId}/history");

        Assert.Equal(HttpStatusCode.NoContent, firstReview.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, repeatedReview.StatusCode);
        var submissions = await listResponse.Content.ReadFromJsonAsync<SubmissionResponse[]>();
        Assert.Equal("Reviewed", Assert.Single(submissions!).Status);
        var history = await historyResponse.Content.ReadFromJsonAsync<SubmissionHistoryResponse[]>()
            ?? throw new InvalidOperationException("The history response was empty.");
        Assert.Single(history!, item => item.EventType == "Reviewed");
    }

    [Fact]
    public async Task ReviewSubmission_ReturnsNotFoundForUnknownSubmission()
    {
        client.DefaultRequestHeaders.Add("X-Test-Role", "Instructor");

        var response = await client.PostAsync($"/api/submissions/{Guid.NewGuid()}/review", content: null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ReviewSubmission_RequiresInstructorRole()
    {
        client.DefaultRequestHeaders.Add("X-Test-Role", "Student");

        var response = await client.PostAsync($"/api/submissions/{Guid.NewGuid()}/review", content: null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetSubmissionHistory_ReturnsAllEventsChronologically()
    {
        var assignmentId = Guid.NewGuid();
        var submissionId = Guid.NewGuid();
        var student = new Student(Guid.NewGuid(), "Ada Student");
        var submittedAt = new DateTimeOffset(2026, 1, 2, 12, 0, 0, TimeSpan.Zero);
        var submission = new Submission(
            submissionId,
            assignmentId,
            student.StudentId,
            "My solution",
            SubmissionStatus.Submitted,
            submittedAt);
        submission.ModifyContent("Updated solution", submittedAt.AddHours(1));
        await SeedAsync(new Assignment(assignmentId, "Algorithms"), student, submission);
        client.DefaultRequestHeaders.Add("X-Test-Role", "Instructor");

        var reviewResponse = await client.PostAsync($"/api/submissions/{submissionId}/review", content: null);
        var historyResponse = await client.GetAsync($"/api/submissions/{submissionId}/history");

        Assert.Equal(HttpStatusCode.NoContent, reviewResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);
        var history = await historyResponse.Content.ReadFromJsonAsync<SubmissionHistoryResponse[]>()
            ?? throw new InvalidOperationException("The history response was empty.");
        Assert.Equal(
            new[] { "Submitted", "Modified", "Reviewed" },
            history.Select(item => item.EventType));
        Assert.Equal(history.OrderBy(item => item.TimestampUtc).Select(item => item.TimestampUtc), history.Select(item => item.TimestampUtc));
        Assert.All(history, item => Assert.False(string.IsNullOrWhiteSpace(item.Description)));
    }

    [Fact]
    public async Task GetSubmissionHistory_ReturnsEmptyListForSubmissionWithoutEvents()
    {
        var assignmentId = Guid.NewGuid();
        var submissionId = Guid.NewGuid();
        var student = new Student(Guid.NewGuid(), "Ada Student");
        await SeedAsync(
            new Assignment(assignmentId, "Algorithms"),
            student,
            new Submission(submissionId, assignmentId, student.StudentId, "Draft", SubmissionStatus.Draft, null));
        client.DefaultRequestHeaders.Add("X-Test-Role", "Instructor");

        var response = await client.GetAsync($"/api/submissions/{submissionId}/history");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(await response.Content.ReadFromJsonAsync<SubmissionHistoryResponse[]>() ?? Array.Empty<SubmissionHistoryResponse>());
    }

    [Fact]
    public async Task GetSubmissionHistory_ReturnsNotFoundForUnknownSubmission()
    {
        client.DefaultRequestHeaders.Add("X-Test-Role", "Instructor");

        var response = await client.GetAsync($"/api/submissions/{Guid.NewGuid()}/history");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetSubmissionHistory_RequiresInstructorRole()
    {
        client.DefaultRequestHeaders.Add("X-Test-Role", "Student");

        var response = await client.GetAsync($"/api/submissions/{Guid.NewGuid()}/history");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private async Task SeedAsync(Assignment assignment, Student student, Submission submission)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AssignmentsDbContext>();
        context.Assignments.Add(assignment);
        context.Students.Add(student);
        context.Submissions.Add(submission);
        await context.SaveChangesAsync();
    }
}

public sealed class SubmissionApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Assignments"] = "Host=localhost;Database=assignment_submissions_tests;Username=postgres;Password=unused",
                ["Authentication:Authority"] = "https://issuer.example.test",
                ["Authentication:Audience"] = "assignment-api"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<AssignmentsDbContext>();
            services.RemoveAll<DbContextOptions<AssignmentsDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AssignmentsDbContext>>();
            services.AddDbContext<AssignmentsDbContext>(options =>
                options.UseInMemoryDatabase("SubmissionEndpointTests"));
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthenticationHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthenticationHandler.SchemeName;
            }).AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                TestAuthenticationHandler.SchemeName,
                _ => { });
        });
    }
}

public sealed class TestAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Test-Role", out var roles))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "integration-test"), new Claim(ClaimTypes.Role, roles.ToString())],
            SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
