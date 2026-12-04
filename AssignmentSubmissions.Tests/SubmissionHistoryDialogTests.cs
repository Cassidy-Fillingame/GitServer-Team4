using AssignmentSubmissions.Contracts;
using AssignmentSubmissions.Web.Components;
using Bunit;

namespace AssignmentSubmissions.Tests;

public sealed class SubmissionHistoryDialogTests : BunitContext
{
    [Fact]
    public void RendersEventsInChronologicalOrder()
    {
        var earlierEvent = new SubmissionHistoryResponse(
            Guid.NewGuid(),
            "Submitted",
            new DateTimeOffset(2026, 1, 2, 12, 0, 0, TimeSpan.Zero),
            "Submission submitted.");
        var laterEvent = new SubmissionHistoryResponse(
            Guid.NewGuid(),
            "Reviewed",
            new DateTimeOffset(2026, 1, 2, 13, 0, 0, TimeSpan.Zero),
            "Submission reviewed by an instructor.");

        var cut = Render<SubmissionHistoryDialog>(parameters => parameters
            .Add(component => component.StudentName, "Ada Lovelace")
            .Add(component => component.Events, [laterEvent, earlierEvent]));

        var renderedEvents = cut.FindAll(".history-timeline li");

        Assert.Equal(2, renderedEvents.Count);
        Assert.Contains("Submitted", renderedEvents[0].TextContent);
        Assert.Contains("Reviewed", renderedEvents[1].TextContent);
        Assert.Contains("Submission submitted.", renderedEvents[0].TextContent);
    }

    [Fact]
    public void DisplaysHistoryLoadingAndEmptyStates()
    {
        var loading = Render<SubmissionHistoryDialog>(parameters =>
            parameters.Add(component => component.IsLoading, true));
        Assert.Contains("Loading submission history...", loading.Markup);

        var empty = Render<SubmissionHistoryDialog>();
        Assert.Contains("No history is recorded for this submission.", empty.Markup);
    }

    [Fact]
    public void DisplaysHistoryErrorState()
    {
        var cut = Render<SubmissionHistoryDialog>(parameters =>
            parameters.Add(component => component.ErrorMessage, "History could not be loaded."));

        Assert.Contains("History could not be loaded.", cut.Markup);
        Assert.Contains("role=\"alert\"", cut.Markup);
    }
}
