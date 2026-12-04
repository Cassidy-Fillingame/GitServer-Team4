using AssignmentSubmissions.Domain.Entities;
using AssignmentSubmissions.Infrastructure.Persistence;
using AssignmentSubmissions.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissions.Tests;

public sealed class SubmissionRepositoryTests
{
    [Fact]
    public async Task GetByAssignmentAsync_ReturnsOnlyMatchingSubmissionsWithStudentDetails()
    {
        var databaseName = Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<AssignmentsDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        await using var context = new AssignmentsDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var targetAssignmentId = Guid.NewGuid();
        var otherAssignmentId = Guid.NewGuid();
        var student = new Student(Guid.NewGuid(), "Ada Student");
        context.Assignments.AddRange(
            new Assignment(targetAssignmentId, "Target assignment"),
            new Assignment(otherAssignmentId, "Other assignment"));
        context.Students.Add(student);
        context.Submissions.AddRange(
            new Submission(Guid.NewGuid(), targetAssignmentId, student.StudentId, "First response", SubmissionStatus.Submitted, DateTimeOffset.UtcNow),
            new Submission(Guid.NewGuid(), otherAssignmentId, student.StudentId, "Unrelated response", SubmissionStatus.Draft, null));
        await context.SaveChangesAsync();

        var repository = new SubmissionRepository(context, TimeProvider.System);
        var results = await repository.GetByAssignmentAsync(targetAssignmentId, CancellationToken.None);

        var submission = Assert.Single(results);
        Assert.Equal(targetAssignmentId, submission.AssignmentId);
        Assert.Equal("Ada Student", submission.Student.Name);
        Assert.Equal("First response", submission.Content);
    }

    [Fact]
    public async Task AssignmentExistsAsync_ReturnsFalseForUnknownAssignment()
    {
        var databaseName = Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<AssignmentsDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        await using var context = new AssignmentsDbContext(options);
        await context.Database.EnsureCreatedAsync();
        var repository = new SubmissionRepository(context, TimeProvider.System);

        var exists = await repository.AssignmentExistsAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(exists);
    }

    [Fact]
    public async Task MarkAsReviewedAsync_PersistsReviewedStatus()
    {
        var databaseName = Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<AssignmentsDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        var assignmentId = Guid.NewGuid();
        var student = new Student(Guid.NewGuid(), "Ada Student");
        var submissionId = Guid.NewGuid();

        await using (var context = new AssignmentsDbContext(options))
        {
            context.Assignments.Add(new Assignment(assignmentId, "Target assignment"));
            context.Students.Add(student);
            context.Submissions.Add(new Submission(
                submissionId,
                assignmentId,
                student.StudentId,
                "First response",
                SubmissionStatus.Submitted,
                DateTimeOffset.UtcNow));
            await context.SaveChangesAsync();
        }

        await using (var context = new AssignmentsDbContext(options))
        {
            var repository = new SubmissionRepository(context, TimeProvider.System);
            var updated = await repository.MarkAsReviewedAsync(submissionId, CancellationToken.None);
            Assert.True(updated);
        }

        await using (var context = new AssignmentsDbContext(options))
        {
            var submission = await context.Submissions.SingleAsync(item => item.SubmissionId == submissionId);
            Assert.Equal(SubmissionStatus.Reviewed, submission.Status);
        }
    }

    [Fact]
    public async Task MarkAsReviewedAsync_ReturnsFalseForUnknownSubmission()
    {
        var databaseName = Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<AssignmentsDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        await using var context = new AssignmentsDbContext(options);
        var repository = new SubmissionRepository(context, TimeProvider.System);

        var updated = await repository.MarkAsReviewedAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(updated);
    }

    [Fact]
    public async Task GetHistoryAsync_ReturnsEventsChronologically()
    {
        var databaseName = Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<AssignmentsDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        var assignmentId = Guid.NewGuid();
        var student = new Student(Guid.NewGuid(), "Ada Student");
        var submissionId = Guid.NewGuid();
        var submittedAt = new DateTimeOffset(2026, 1, 2, 12, 0, 0, TimeSpan.Zero);
        var modifiedAt = submittedAt.AddHours(1);
        var submission = new Submission(
            submissionId,
            assignmentId,
            student.StudentId,
            "First response",
            SubmissionStatus.Submitted,
            submittedAt);
        submission.ModifyContent("Edited response", modifiedAt);

        await using var context = new AssignmentsDbContext(options);
        context.Assignments.Add(new Assignment(assignmentId, "Target assignment"));
        context.Students.Add(student);
        context.Submissions.Add(submission);
        await context.SaveChangesAsync();
        var repository = new SubmissionRepository(context, TimeProvider.System);

        var history = await repository.GetHistoryAsync(submissionId, CancellationToken.None);

        Assert.NotNull(history);
        Assert.Equal(
            new[] { SubmissionHistoryEventType.Submitted, SubmissionHistoryEventType.Modified },
            history.Select(item => item.EventType));
        Assert.Equal(new[] { submittedAt, modifiedAt }, history.Select(item => item.TimestampUtc));
    }

    [Fact]
    public async Task GetHistoryAsync_ReturnsNullForUnknownSubmission()
    {
        var databaseName = Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<AssignmentsDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        await using var context = new AssignmentsDbContext(options);
        var repository = new SubmissionRepository(context, TimeProvider.System);

        var history = await repository.GetHistoryAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(history);
    }
}
