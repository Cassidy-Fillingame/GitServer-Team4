extern alias GitServerClientAssembly;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using AssignmentListItem = GitServerClientAssembly::GitServerClient.Contracts.AssignmentListItem;
using AvailableAssignmentsContainer = GitServerClientAssembly::GitServerClient.Components.Assignments.AvailableAssignmentsContainer;
using AssignmentListItemCard = GitServerClientAssembly::GitServerClient.Components.Assignments.AssignmentListItemCard;

namespace GitServerApi.Tests;

public sealed class AvailableAssignmentsContainerTests
{
    [Fact]
    public async Task RendersLoadingState()
    {
        var html = await RenderAsync(new Dictionary<string, object?>
        {
            [nameof(AvailableAssignmentsContainer.IsLoading)] = true
        });

        Assert.Contains("Loading assignments...", html);
        Assert.Contains("role=\"status\"", html);
    }

    [Fact]
    public async Task RendersFriendlyEmptyState()
    {
        var html = await RenderAsync(new Dictionary<string, object?>());

        Assert.Contains("There are no active assignments right now.", html);
    }

    [Fact]
    public async Task RendersRetryableErrorState()
    {
        var html = await RenderAsync(new Dictionary<string, object?>
        {
            [nameof(AvailableAssignmentsContainer.ErrorMessage)] = "Assignments could not be loaded."
        });

        Assert.Contains("Assignments could not be loaded.", html);
        Assert.Contains("Try again", html);
    }

    [Fact]
    public async Task RendersAssignmentCardsWithDueDateForLocalFormatting()
    {
        var assignment = new AssignmentListItem(
            Guid.NewGuid(),
            "Sprint Retrospective",
            "Review the sprint.",
            DateTimeOffset.Parse("2026-12-18T22:00:00+00:00"));
        var html = await RenderAsync(new Dictionary<string, object?>
        {
            [nameof(AvailableAssignmentsContainer.Assignments)] = new[] { assignment }
        });

        Assert.Contains("Sprint Retrospective", html);
        Assert.Contains("Review the sprint.", html);
        Assert.Contains("data-local-time", html);
        Assert.Contains("UTC", html);
    }

    [Fact]
    public async Task RendersEveryFieldForMultipleAssignments()
    {
        var first = new AssignmentListItem(
            Guid.NewGuid(),
            "Sprint Retrospective",
            "Review the sprint.",
            DateTimeOffset.Parse("2026-12-18T22:00:00+00:00"));
        var second = new AssignmentListItem(
            Guid.NewGuid(),
            "Database Design",
            "Submit the normalized schema.",
            DateTimeOffset.Parse("2026-12-20T18:30:00+00:00"));

        var html = await RenderAsync(new Dictionary<string, object?>
        {
            [nameof(AvailableAssignmentsContainer.Assignments)] = new[] { first, second }
        });

        Assert.Contains("Sprint Retrospective", html);
        Assert.Contains("Review the sprint.", html);
        Assert.Contains("Database Design", html);
        Assert.Contains("Submit the normalized schema.", html);
        Assert.Equal(2, CountOccurrences(html, "data-local-time"));
        Assert.Equal(2, CountOccurrences(html, "Due:"));
    }

    [Fact]
    public async Task RendersFallbackTextForBlankNameAndDescription()
    {
        var assignment = new AssignmentListItem(
            Guid.NewGuid(),
            " ",
            " ",
            DateTimeOffset.Parse("2026-12-18T22:00:00+00:00"));

        var html = await RenderAsync(new Dictionary<string, object?>
        {
            [nameof(AvailableAssignmentsContainer.Assignments)] = new[] { assignment }
        });

        Assert.Contains("Assignment name unavailable", html);
        Assert.Contains("Description unavailable", html);
    }

    [Fact]
    public async Task AssignmentItemCardUsesSemanticLabels()
    {
        var assignment = new AssignmentListItem(
            Guid.NewGuid(),
            "Sprint Retrospective",
            "Review the sprint.",
            DateTimeOffset.Parse("2026-12-18T22:00:00+00:00"));
        var html = await RenderAsync<AssignmentListItemCard>(
            new Dictionary<string, object?>
            {
                [nameof(AssignmentListItemCard.Assignment)] = assignment
            });

        Assert.Contains("aria-labelledby=", html);
        Assert.Contains("Description:", html);
        Assert.Contains("Due:", html);
        Assert.Contains("data-local-time", html);
    }

    private static async Task<string> RenderAsync(Dictionary<string, object?> parameters)
    {
        return await RenderAsync<AvailableAssignmentsContainer>(parameters);
    }

    private static async Task<string> RenderAsync<TComponent>(Dictionary<string, object?> parameters)
        where TComponent : IComponent
    {
        using var serviceProvider = new ServiceCollection()
            .AddLogging()
            .BuildServiceProvider();
        await using var renderer = new HtmlRenderer(
            serviceProvider,
            serviceProvider.GetRequiredService<ILoggerFactory>());

        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<TComponent>(
                ParameterView.FromDictionary(parameters));

            return component.ToHtmlString();
        });
    }

    private static int CountOccurrences(string text, string value)
    {
        return (text.Length - text.Replace(value, string.Empty, StringComparison.Ordinal).Length)
            / value.Length;
    }
}
