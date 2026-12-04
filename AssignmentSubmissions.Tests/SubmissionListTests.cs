using AssignmentSubmissions.Contracts;
using AssignmentSubmissions.Web.Components;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace AssignmentSubmissions.Tests;

public sealed class SubmissionListTests : BunitContext
{
    [Fact]
    public void RendersSubmissionSummaryAndOpensContentAction()
    {
        SubmissionResponse? viewedSubmission = null;
        var submission = CreateSubmission("Ada Lovelace", "Submitted", "A solution");
        var cut = Render<SubmissionList>(parameters => parameters
            .Add(component => component.HasSelectedAssignment, true)
            .Add(component => component.Submissions, [submission])
            .Add(component => component.OnViewSubmission,
                EventCallback.Factory.Create<SubmissionResponse>(this, value => viewedSubmission = value)));

        Assert.Contains("Ada Lovelace", cut.Markup);
        Assert.Contains("Submitted", cut.Markup);
        Assert.Contains("Not submitted", cut.Markup);

        cut.Find("button.view-button").Click();

        Assert.Same(submission, viewedSubmission);
    }

    [Fact]
    public void SearchFiltersSubmissionsByStudentNameIgnoringCase()
    {
        var cut = Render<SubmissionList>(parameters => parameters
            .Add(component => component.HasSelectedAssignment, true)
            .Add(component => component.Submissions,
            [
                CreateSubmission("Ada Lovelace", "Submitted", "Ada's work"),
                CreateSubmission("Grace Hopper", "Graded", "Grace's work")
            ]));

        cut.Find("#student-search").Input("ADA");

        Assert.Contains("Ada Lovelace", cut.Markup);
        Assert.DoesNotContain("Grace Hopper", cut.Markup);
        Assert.Contains("1 of 2 submissions", cut.Markup);
    }

    [Fact]
    public void ReviewActionInvokesCallbackForSelectedSubmission()
    {
        SubmissionResponse? reviewedSubmission = null;
        var submission = CreateSubmission("Ada Lovelace", "Submitted", "A solution");
        var cut = Render<SubmissionList>(parameters => parameters
            .Add(component => component.HasSelectedAssignment, true)
            .Add(component => component.Submissions, [submission])
            .Add(component => component.OnReviewSubmission,
                EventCallback.Factory.Create<SubmissionResponse>(this, value => reviewedSubmission = value)));

        cut.Find("button.review-button").Click();

        Assert.Same(submission, reviewedSubmission);
    }

    [Fact]
    public void HistoryActionInvokesCallbackForSelectedSubmission()
    {
        SubmissionResponse? selectedSubmission = null;
        var submission = CreateSubmission("Ada Lovelace", "Submitted", "A solution");
        var cut = Render<SubmissionList>(parameters => parameters
            .Add(component => component.HasSelectedAssignment, true)
            .Add(component => component.Submissions, [submission])
            .Add(component => component.OnViewHistory,
                EventCallback.Factory.Create<SubmissionResponse>(this, value => selectedSubmission = value)));

        cut.Find("button.history-button").Click();

        Assert.Same(submission, selectedSubmission);
    }

    [Fact]
    public void ShowsPromptAndEmptyResultsMessage()
    {
        var initial = Render<SubmissionList>();
        Assert.Contains("Choose an assignment", initial.Markup);

        var empty = Render<SubmissionList>(parameters =>
            parameters.Add(component => component.HasSelectedAssignment, true));

        Assert.Contains("No submissions found for this assignment.", empty.Markup);
    }

    private static SubmissionResponse CreateSubmission(string studentName, string status, string content)
    {
        return new SubmissionResponse(Guid.NewGuid(), studentName, null, status, content);
    }
}
