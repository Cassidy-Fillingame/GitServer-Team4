using GitServerApplication.Contracts;
using GitServerApplication.Repositories;
using GitServerApplication.Services;
using GitServerDomain.Entities;
using Xunit;

namespace GitServerApi.Tests;

public sealed class AssignmentServiceTests
{
    [Fact]
    public async Task CreateAsync_PersistsAssignmentAndPreservesDueDateOffset()
    {
        var repository = new InMemoryAssignmentRepository();
        var service = new AssignmentService(repository);
        var dueDate = DateTimeOffset.Parse("2026-12-18T17:00:00-05:00");

        var created = await service.CreateAsync(
            new CreateAssignmentCommand("Sprint Retrospective", "Review the sprint.", dueDate),
            CancellationToken.None);

        Assert.NotNull(repository.SavedAssignment);
        Assert.Equal(created.AssignmentId, repository.SavedAssignment.AssignmentId);
        Assert.Equal(dueDate.ToUniversalTime(), repository.SavedAssignment.DueDate);
        Assert.Equal(TimeSpan.Zero, created.DueDate.Offset);
    }

    [Fact]
    public async Task CreateAsync_StoresTrimmedCaseNormalizedNameKey()
    {
        var repository = new InMemoryAssignmentRepository();
        var service = new AssignmentService(repository);

        await service.CreateAsync(
            new CreateAssignmentCommand(
                " \tSprint Retrospective  ",
                "Review the sprint.",
                DateTimeOffset.UtcNow),
            CancellationToken.None);

        Assert.NotNull(repository.SavedAssignment);
        Assert.Equal(" \tSprint Retrospective  ", repository.SavedAssignment.Name);
        Assert.Equal("SPRINT RETROSPECTIVE", repository.SavedAssignment.NormalizedName);
    }

    [Theory]
    [InlineData(" ", "Description")]
    [InlineData("Name", "\t")]
    public async Task CreateAsync_RejectsBlankRequiredText(string name, string description)
    {
        var repository = new InMemoryAssignmentRepository();
        var service = new AssignmentService(repository);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(
            new CreateAssignmentCommand(name, description, DateTimeOffset.UtcNow),
            CancellationToken.None));

        Assert.Null(repository.SavedAssignment);
    }

    [Fact]
    public async Task CreateAsync_RejectsValuesBeyondConfiguredMaximumLengths()
    {
        var repository = new InMemoryAssignmentRepository();
        var service = new AssignmentService(repository);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(
            new CreateAssignmentCommand(
                new string('n', Assignment.NameMaxLength + 1),
                "Description",
                DateTimeOffset.UtcNow),
            CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(
            new CreateAssignmentCommand(
                "Name",
                new string('d', Assignment.DescriptionMaxLength + 1),
                DateTimeOffset.UtcNow),
            CancellationToken.None));

        Assert.Null(repository.SavedAssignment);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMatchingAssignment()
    {
        var repository = new InMemoryAssignmentRepository();
        var service = new AssignmentService(repository);
        var created = await service.CreateAsync(
            new CreateAssignmentCommand(
                "Sprint Retrospective",
                "Review the sprint.",
                DateTimeOffset.Parse("2026-12-18T17:00:00-05:00")),
            CancellationToken.None);

        var retrieved = await service.GetByIdAsync(created.AssignmentId, CancellationToken.None);

        Assert.Equal(created, retrieved);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenAssignmentDoesNotExist()
    {
        var service = new AssignmentService(new InMemoryAssignmentRepository());

        var retrieved = await service.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(retrieved);
    }

    [Fact]
    public async Task GetActiveAsync_UsesCurrentUtcAndMapsAssignments()
    {
        var repository = new InMemoryAssignmentRepository();
        var currentUtc = DateTimeOffset.UtcNow;
        await repository.AddAsync(
            Assignment.Create("Expired", "Already due.", currentUtc.AddMinutes(-1)),
            CancellationToken.None);
        var activeAssignment = Assignment.Create(
            "Available",
            "Still available.",
            currentUtc.AddMinutes(1));
        await repository.AddAsync(activeAssignment, CancellationToken.None);
        var service = new AssignmentService(repository);

        var assignments = await service.GetActiveAsync(CancellationToken.None);

        var assignment = Assert.Single(assignments);
        Assert.Equal(activeAssignment.AssignmentId, assignment.AssignmentId);
        Assert.Equal(activeAssignment.Name, assignment.Name);
        Assert.Equal(activeAssignment.Description, assignment.Description);
        Assert.Equal(activeAssignment.DueDate, assignment.DueDate);
        Assert.Equal(TimeSpan.Zero, repository.ActiveQueryTime?.Offset);
    }

    private sealed class InMemoryAssignmentRepository : IAssignmentRepository
    {
        private readonly List<Assignment> assignments = [];

        public Assignment? SavedAssignment { get; private set; }

        public DateTimeOffset? ActiveQueryTime { get; private set; }

        public Task AddAsync(Assignment assignment, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SavedAssignment = assignment;
            assignments.Add(assignment);
            return Task.CompletedTask;
        }

        public Task<Assignment?> GetByIdAsync(Guid assignmentId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(
                assignments.SingleOrDefault(assignment => assignment.AssignmentId == assignmentId));
        }

        public Task<IReadOnlyList<Assignment>> GetActiveAsync(
            DateTimeOffset currentUtc,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ActiveQueryTime = currentUtc;
            IReadOnlyList<Assignment> activeAssignments = assignments
                .Where(assignment => assignment.DueDate >= currentUtc)
                .OrderBy(assignment => assignment.DueDate)
                .ThenBy(assignment => assignment.AssignmentId)
                .ToArray();

            return Task.FromResult(activeAssignments);
        }
    }
}
