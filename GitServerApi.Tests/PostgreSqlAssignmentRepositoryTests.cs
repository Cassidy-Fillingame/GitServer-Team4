using GitServerDomain.Entities;
using GitServerApplication.Exceptions;
using GitServerInfrastructure.Data;
using GitServerInfrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GitServerApi.Tests;

public sealed class PostgreSqlAssignmentRepositoryTests
{
    [PostgreSqlFact]
    public async Task AddAsync_PersistsAssignmentInPostgreSql()
    {
        var connectionString = PostgreSqlTestConnection.GetRequiredConnectionString();
        var options = new DbContextOptionsBuilder<GitServerDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using var dbContext = new GitServerDbContext(options);
        await dbContext.Database.MigrateAsync();
        var repository = new AssignmentRepository(dbContext);
        var dueDate = DateTimeOffset.Parse("2026-12-18T17:00:00-05:00");
        var assignment = Assignment.Create("PostgreSQL integration test", "Persistence check.", dueDate);

        await repository.AddAsync(assignment, CancellationToken.None);

        var persisted = await dbContext.Assignments
            .AsNoTracking()
            .SingleAsync(item => item.AssignmentId == assignment.AssignmentId);

        Assert.Equal(assignment.AssignmentId, persisted.AssignmentId);
        Assert.Equal(dueDate.ToUniversalTime(), persisted.DueDate);
        Assert.Equal(TimeSpan.Zero, persisted.DueDate.Offset);

        dbContext.Assignments.Remove(await dbContext.Assignments.SingleAsync(
            item => item.AssignmentId == assignment.AssignmentId));
        await dbContext.SaveChangesAsync();
    }

    [PostgreSqlFact]
    public async Task AddAsync_RejectsCaseInsensitiveNameDuplicateAfterTrimming()
    {
        var connectionString = PostgreSqlTestConnection.GetRequiredConnectionString();
        var options = new DbContextOptionsBuilder<GitServerDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        var name = $"Assignment {Guid.NewGuid():N}";
        var dueDate = DateTimeOffset.Parse("2026-12-18T17:00:00-05:00");
        var original = Assignment.Create(name, "First row.", dueDate);
        var duplicate = Assignment.Create($" \t{name.ToLowerInvariant()}  ", "Duplicate row.", dueDate);

        await using var dbContext = new GitServerDbContext(options);
        await dbContext.Database.MigrateAsync();
        try
        {
            await new AssignmentRepository(dbContext).AddAsync(original, CancellationToken.None);

            await using (var duplicateContext = new GitServerDbContext(options))
            {
                var duplicateRepository = new AssignmentRepository(duplicateContext);

                await Assert.ThrowsAsync<DuplicateAssignmentNameException>(
                    () => duplicateRepository.AddAsync(duplicate, CancellationToken.None));
            }

            var persisted = await dbContext.Assignments
                .AsNoTracking()
                .SingleAsync(item => item.AssignmentId == original.AssignmentId);
            Assert.Equal(name, persisted.Name);
        }
        finally
        {
            var existing = await dbContext.Assignments
                .SingleOrDefaultAsync(item => item.AssignmentId == original.AssignmentId);
            if (existing is not null)
            {
                dbContext.Assignments.Remove(existing);
                await dbContext.SaveChangesAsync();
            }
        }
    }

    [PostgreSqlFact]
    public async Task GetActiveAsync_FiltersAndOrdersAssignmentsInPostgreSql()
    {
        var connectionString = PostgreSqlTestConnection.GetRequiredConnectionString();
        var options = new DbContextOptionsBuilder<GitServerDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        var currentUtc = DateTimeOffset.Parse("2026-12-04T22:00:00+00:00");
        var assignments = new[]
        {
            Assignment.Create("Expired active-list test", "Past due.", currentUtc.AddTicks(-1)),
            Assignment.Create("Boundary active-list test", "Due now.", currentUtc),
            Assignment.Create("Later active-list test", "Due later.", currentUtc.AddDays(2)),
            Assignment.Create("Sooner active-list test", "Due sooner.", currentUtc.AddDays(1))
        };

        await using var dbContext = new GitServerDbContext(options);
        await dbContext.Database.MigrateAsync();
        try
        {
            var repository = new AssignmentRepository(dbContext);
            foreach (var assignment in assignments)
            {
                await repository.AddAsync(assignment, CancellationToken.None);
            }

            var activeAssignments = await repository.GetActiveAsync(
                currentUtc,
                CancellationToken.None);

            Assert.Equal(
                ["Boundary active-list test", "Sooner active-list test", "Later active-list test"],
                activeAssignments
                    .Where(assignment => assignments.Any(item => item.AssignmentId == assignment.AssignmentId))
                    .Select(assignment => assignment.Name));
        }
        finally
        {
            var testIds = assignments.Select(assignment => assignment.AssignmentId).ToArray();
            var persisted = await dbContext.Assignments
                .Where(assignment => testIds.Contains(assignment.AssignmentId))
                .ToListAsync();
            dbContext.Assignments.RemoveRange(persisted);
            await dbContext.SaveChangesAsync();
        }
    }
}

internal sealed class PostgreSqlFactAttribute : FactAttribute
{
    public PostgreSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(
                Environment.GetEnvironmentVariable(PostgreSqlTestConnection.ConnectionStringVariable)))
        {
            Skip = $"Set {PostgreSqlTestConnection.ConnectionStringVariable} to a dedicated PostgreSQL test database.";
        }
    }
}

internal static class PostgreSqlTestConnection
{
    public const string ConnectionStringVariable = "GITSERVER_POSTGRES_TEST_CONNECTION_STRING";

    public static string GetRequiredConnectionString()
    {
        return Environment.GetEnvironmentVariable(ConnectionStringVariable)
            ?? throw new InvalidOperationException(
                $"Environment variable '{ConnectionStringVariable}' is required for PostgreSQL integration tests.");
    }
}
