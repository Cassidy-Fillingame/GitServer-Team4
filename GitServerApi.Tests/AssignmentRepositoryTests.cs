using GitServerDomain.Entities;
using GitServerInfrastructure.Data;
using GitServerInfrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace GitServerApi.Tests;

public sealed class AssignmentRepositoryTests
{
    [Fact]
    public async Task AddAsync_PersistsAssignment()
    {
        var options = new DbContextOptionsBuilder<GitServerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var dbContext = new GitServerDbContext(options);
        var repository = new AssignmentRepository(dbContext);
        var assignment = Assignment.Create(
            "Sprint Retrospective",
            "Review the sprint.",
            DateTimeOffset.Parse("2026-12-18T17:00:00-05:00"));

        await repository.AddAsync(assignment, CancellationToken.None);

        var persisted = await dbContext.Assignments.SingleAsync();
        Assert.Equal(assignment.AssignmentId, persisted.AssignmentId);
        Assert.Equal(assignment.Name, persisted.Name);
        Assert.Equal(assignment.NormalizedName, persisted.NormalizedName);
        Assert.Equal(assignment.Description, persisted.Description);
        Assert.Equal(assignment.DueDate, persisted.DueDate);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullForUnknownAssignment()
    {
        var options = new DbContextOptionsBuilder<GitServerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var dbContext = new GitServerDbContext(options);
        var repository = new AssignmentRepository(dbContext);

        var assignment = await repository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(assignment);
    }

    [Fact]
    public async Task GetActiveAsync_ReturnsDueAndFutureAssignmentsOrderedByDueDateThenId()
    {
        var options = new DbContextOptionsBuilder<GitServerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var dbContext = new GitServerDbContext(options);
        var repository = new AssignmentRepository(dbContext);
        var currentUtc = DateTimeOffset.Parse("2026-12-04T17:00:00+00:00");
        var assignments = new[]
        {
            Assignment.Create("Expired", "Already due.", currentUtc.AddTicks(-1)),
            Assignment.Create("Due now", "Due at the boundary.", currentUtc),
            Assignment.Create("Later", "Due later.", currentUtc.AddDays(2)),
            Assignment.Create("Sooner", "Due sooner.", currentUtc.AddDays(1))
        };

        foreach (var assignment in assignments)
        {
            await repository.AddAsync(assignment, CancellationToken.None);
        }

        var activeAssignments = await repository.GetActiveAsync(currentUtc, CancellationToken.None);
        var expectedIds = assignments
            .Where(assignment => assignment.DueDate >= currentUtc)
            .OrderBy(assignment => assignment.DueDate)
            .ThenBy(assignment => assignment.AssignmentId)
            .Select(assignment => assignment.AssignmentId);

        Assert.Equal(expectedIds, activeAssignments.Select(assignment => assignment.AssignmentId));
        Assert.DoesNotContain(activeAssignments, assignment => assignment.Name == "Expired");
    }

    [Fact]
    public void AssignmentModel_UsesPostgreSqlTimestampWithTimeZone()
    {
        var options = new DbContextOptionsBuilder<GitServerDbContext>()
            .UseNpgsql("Host=localhost;Database=GitServerTeam4Tests;Username=postgres")
            .Options;
        using var dbContext = new GitServerDbContext(options);

        var property = dbContext.Model
            .FindEntityType(typeof(Assignment))!
            .FindProperty(nameof(Assignment.DueDate))!;

        Assert.Equal("timestamp with time zone", property.GetColumnType());
        Assert.Equal("uuid", dbContext.Model.FindEntityType(typeof(Assignment))!
            .FindProperty(nameof(Assignment.AssignmentId))!
            .GetColumnType());
    }
}
