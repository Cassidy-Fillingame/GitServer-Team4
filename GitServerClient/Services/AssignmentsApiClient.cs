using System.IO;
using System.Net.Http.Json;
using GitServerClient.Contracts;

namespace GitServerClient.Services;

/// <summary>Retrieves active assignments from the GitServer API.</summary>
public sealed class AssignmentsApiClient(HttpClient httpClient)
{
    private const string AssignmentsRoute = "api/assignments";

    /// <summary>Gets active assignments from the API.</summary>
    /// <param name="cancellationToken">A token that cancels the HTTP request.</param>
    /// <returns>The active assignments returned by the API.</returns>
    /// <exception cref="HttpRequestException">The API returned an unsuccessful status code.</exception>
    /// <exception cref="InvalidDataException">The API returned an empty response body.</exception>
    public async Task<IReadOnlyList<AssignmentListItem>> GetActiveAssignmentsAsync(
        CancellationToken cancellationToken)
    {
        var assignments = await httpClient.GetFromJsonAsync<AssignmentListItem[]>(
            AssignmentsRoute,
            cancellationToken);

        return assignments
            ?? throw new InvalidDataException("The assignments API returned an empty response body.");
    }

    /// <summary>Creates an assignment through the API.</summary>
    /// <param name="request">The assignment details to submit.</param>
    /// <param name="cancellationToken">A token that cancels the HTTP request.</param>
    /// <returns>The assignment created by the API.</returns>
    /// <exception cref="HttpRequestException">The API returned an unsuccessful status code.</exception>
    /// <exception cref="InvalidDataException">The API returned an empty response body.</exception>
    public async Task<AssignmentListItem> CreateAssignmentAsync(
        CreateAssignmentRequest request,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync(
            AssignmentsRoute,
            request,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var assignment = await response.Content.ReadFromJsonAsync<AssignmentListItem>(
            cancellationToken);

        return assignment
            ?? throw new InvalidDataException("The assignments API returned an empty response body.");
    }
}
