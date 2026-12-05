extern alias GitServerClientAssembly;

using System.IO;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AssignmentListItem = GitServerClientAssembly::GitServerClient.Contracts.AssignmentListItem;
using CreateAssignmentRequest = GitServerClientAssembly::GitServerClient.Contracts.CreateAssignmentRequest;
using AssignmentsApiClient = GitServerClientAssembly::GitServerClient.Services.AssignmentsApiClient;
using Xunit;

namespace GitServerApi.Tests;

public sealed class AssignmentsApiClientTests
{
    [Fact]
    public async Task GetActiveAssignmentsAsync_RequestsCollectionAndDeserializesAssignments()
    {
        var dueDate = DateTimeOffset.Parse("2026-12-18T22:00:00+00:00");
        var assignment = new AssignmentListItem(
            Guid.NewGuid(),
            "Sprint Retrospective",
            "Review the sprint.",
            dueDate);
        using var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new[] { assignment })
            });
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.example/")
        };
        var client = new AssignmentsApiClient(httpClient);

        var result = await client.GetActiveAssignmentsAsync(CancellationToken.None);

        Assert.Equal("/api/assignments", handler.RequestUri?.AbsolutePath);
        Assert.Equal(new[] { assignment }, result);
    }

    [Fact]
    public async Task GetActiveAssignmentsAsync_ThrowsWhenApiReturnsFailure()
    {
        using var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.example/")
        };
        var client = new AssignmentsApiClient(httpClient);

        await Assert.ThrowsAsync<HttpRequestException>(
            () => client.GetActiveAssignmentsAsync(CancellationToken.None));
    }

    [Fact]
    public async Task GetActiveAssignmentsAsync_ThrowsWhenApiReturnsNullBody()
    {
        using var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("null")
            });
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.example/")
        };
        var client = new AssignmentsApiClient(httpClient);

        await Assert.ThrowsAsync<InvalidDataException>(
            () => client.GetActiveAssignmentsAsync(CancellationToken.None));
    }

    [Fact]
    public async Task GetActiveAssignmentsAsync_ReturnsEmptyList()
    {
        using var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(Array.Empty<AssignmentListItem>())
            });
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.example/")
        };
        var client = new AssignmentsApiClient(httpClient);

        var result = await client.GetActiveAssignmentsAsync(CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task CreateAssignmentAsync_PostsDetailsAndDeserializesCreatedAssignment()
    {
        var dueDate = DateTimeOffset.Parse("2026-12-18T17:00:00-05:00");
        var createdAssignment = new AssignmentListItem(
            Guid.NewGuid(),
            "Sprint Retrospective",
            "Review the sprint.",
            dueDate);
        using var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.Created)
            {
                Content = JsonContent.Create(createdAssignment)
            });
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.example/")
        };
        var client = new AssignmentsApiClient(httpClient);

        var result = await client.CreateAssignmentAsync(
            new CreateAssignmentRequest
            {
                Name = createdAssignment.Name,
                Description = createdAssignment.Description,
                DueDate = createdAssignment.DueDate
            },
            CancellationToken.None);

        Assert.Equal(HttpMethod.Post, handler.RequestMethod);
        Assert.Equal("/api/assignments", handler.RequestUri?.AbsolutePath);
        Assert.NotNull(handler.RequestBody);
        using var requestJson = JsonDocument.Parse(handler.RequestBody);
        Assert.Equal("Sprint Retrospective", requestJson.RootElement.GetProperty("name").GetString());
        Assert.Equal("Review the sprint.", requestJson.RootElement.GetProperty("description").GetString());
        Assert.Equal(dueDate, requestJson.RootElement.GetProperty("dueDate").GetDateTimeOffset());
        Assert.Equal(createdAssignment, result);
    }

    [Fact]
    public async Task CreateAssignmentAsync_ThrowsWhenApiReturnsFailure()
    {
        using var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.Conflict));
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.example/")
        };
        var client = new AssignmentsApiClient(httpClient);

        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.CreateAssignmentAsync(
                new CreateAssignmentRequest
                {
                    Name = "Sprint Retrospective",
                    Description = "Review the sprint.",
                    DueDate = DateTimeOffset.Parse("2026-12-18T17:00:00-05:00")
                },
                CancellationToken.None));

        Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
    }

    private sealed class StubHttpMessageHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }
        public HttpMethod? RequestMethod { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            RequestUri = request.RequestUri;
            RequestMethod = request.Method;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return response;
        }
    }
}
