using System.Net.Http.Headers;
using System.Net.Http.Json;
using AssignmentSubmissions.Contracts;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace AssignmentSubmissions.Web.Services;

/// <summary>
/// Retrieves assignments and submissions from the API.
/// </summary>
public sealed class SubmissionApiClient(HttpClient httpClient, IAccessTokenProvider tokenProvider)
{
    /// <summary>
    /// Gets assignments available for instructor review.
    /// </summary>
    public async Task<IReadOnlyList<AssignmentResponse>> GetAssignmentsAsync(CancellationToken cancellationToken)
    {
        await AddBearerTokenAsync();
        var response = await httpClient.GetAsync("/api/assignments", cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IReadOnlyList<AssignmentResponse>>(cancellationToken)
            ?? Array.Empty<AssignmentResponse>();
    }

    /// <summary>
    /// Gets submissions associated with an assignment.
    /// </summary>
    public async Task<IReadOnlyList<SubmissionResponse>> GetSubmissionsAsync(
        Guid assignmentId,
        CancellationToken cancellationToken)
    {
        await AddBearerTokenAsync();
        var response = await httpClient.GetAsync(
            $"/api/submissions?assignmentId={assignmentId}",
            cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IReadOnlyList<SubmissionResponse>>(cancellationToken)
            ?? Array.Empty<SubmissionResponse>();
    }

    /// <summary>
    /// Marks a submission as reviewed.
    /// </summary>
    /// <param name="submissionId">The submission identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    public async Task MarkAsReviewedAsync(Guid submissionId, CancellationToken cancellationToken)
    {
        await AddBearerTokenAsync();
        using var response = await httpClient.PostAsync(
            $"/api/submissions/{submissionId}/review",
            content: null,
            cancellationToken: cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Gets the lifecycle history of a submission.
    /// </summary>
    /// <param name="submissionId">The submission identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Chronological history events.</returns>
    public async Task<IReadOnlyList<SubmissionHistoryResponse>> GetHistoryAsync(
        Guid submissionId,
        CancellationToken cancellationToken)
    {
        await AddBearerTokenAsync();
        using var response = await httpClient.GetAsync(
            $"/api/submissions/{submissionId}/history",
            cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IReadOnlyList<SubmissionHistoryResponse>>(cancellationToken)
            ?? Array.Empty<SubmissionHistoryResponse>();
    }

    private async Task AddBearerTokenAsync()
    {
        var result = await tokenProvider.RequestAccessToken();
        if (!result.TryGetToken(out var token))
        {
            throw new InvalidOperationException("The identity provider did not return an API access token.");
        }

        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Value);
    }
}
