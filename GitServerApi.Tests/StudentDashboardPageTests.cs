extern alias GitServerClientAssembly;

using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using AssignmentListItem = GitServerClientAssembly::GitServerClient.Contracts.AssignmentListItem;
using AssignmentsApiClient = GitServerClientAssembly::GitServerClient.Services.AssignmentsApiClient;
using ClientProgram = GitServerClientAssembly::Program;
using Xunit;

namespace GitServerApi.Tests;

public sealed class StudentDashboardPageTests
{
    [Fact]
    public async Task InstructorDashboard_ShowsCreateAssignmentFormAndNavigationLink()
    {
        using var factory = new StudentDashboardFactory(
            new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/instructor");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Instructor Dashboard", html);
        Assert.Contains("Create an assignment", html);
        Assert.Contains("assignment-name", html);
        Assert.Contains("assignment-description", html);
        Assert.Contains("assignment-due-date", html);
        Assert.Contains("type=\"datetime-local\"", html);
        Assert.Contains("Create assignment", html);
        Assert.Contains("href=\"instructor\"", html);
    }

    [Fact]
    public async Task Dashboard_FetchesAndDisplaysActiveAssignments()
    {
        var assignment = new AssignmentListItem(
            Guid.NewGuid(),
            "Sprint Retrospective",
            "Review the sprint.",
            DateTimeOffset.Parse("2026-12-18T22:00:00+00:00"));
        using var factory = new StudentDashboardFactory(new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new[] { assignment })
            }));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Student Dashboard", html);
        Assert.Contains("Sprint Retrospective", html);
        Assert.Contains("Review the sprint.", html);
    }

    [Fact]
    public async Task Dashboard_ShowsRetryableErrorWhenApiRequestFails()
    {
        using var factory = new StudentDashboardFactory(
            new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Assignments could not be loaded.", html);
        Assert.Contains("Try again", html);
    }

    [Fact]
    public async Task Dashboard_ShowsEmptyStateWhenApiReturnsNoAssignments()
    {
        using var factory = new StudentDashboardFactory(
            new StubHttpMessageHandler(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(Array.Empty<AssignmentListItem>())
                }));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("There are no active assignments right now.", html);
    }

    [Fact]
    public async Task Dashboard_ShowsRetryableErrorWhenApiReturnsInvalidJson()
    {
        using var factory = new StudentDashboardFactory(
            new StubHttpMessageHandler(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{", Encoding.UTF8, "application/json")
                }));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Assignments could not be loaded.", html);
        Assert.Contains("Try again", html);
    }

    [Fact]
    public async Task Dashboard_ShowsRetryableErrorWhenApiReturnsNullBody()
    {
        using var factory = new StudentDashboardFactory(
            new StubHttpMessageHandler(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("null", Encoding.UTF8, "application/json")
                }));
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Assignments could not be loaded.", html);
        Assert.Contains("Try again", html);
    }

    [Fact]
    public async Task Dashboard_ShowsRetryableErrorWhenApiRequestTimesOut()
    {
        using var factory = new StudentDashboardFactory(new TimeoutHttpMessageHandler());
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Loading assignments timed out.", html);
        Assert.Contains("Try again", html);
    }

    private sealed class StudentDashboardFactory(HttpMessageHandler apiHandler)
        : WebApplicationFactory<ClientProgram>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(Environments.Development);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<AssignmentsApiClient>();
                services.AddSingleton(new AssignmentsApiClient(
                    new HttpClient(apiHandler)
                    {
                        BaseAddress = new Uri("https://assignments.test/")
                    }));
            });
        }
    }

    private sealed class StubHttpMessageHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(response);
        }
    }

    private sealed class TimeoutHttpMessageHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromException<HttpResponseMessage>(
                new OperationCanceledException("The request timed out."));
        }
    }
}
