# Architecture

The solution separates the API, domain model, response contracts, and EF Core infrastructure:

- `AssignmentSubmissions.Api` registers Minimal API routes, authentication, authorization, dependency injection, logging, and SQL Server configuration.
- `AssignmentSubmissions.Application` coordinates the submission-review use case and depends only on the Domain layer.
- `AssignmentSubmissions.Domain` contains assignment, student, submission entities, lifecycle history events, status, and a repository interface. It does not depend on ASP.NET Core or EF Core.
- `AssignmentSubmissions.Contracts` contains the response record.
- `AssignmentSubmissions.Infrastructure` implements persistence with EF Core configurations and the repository.
- `AssignmentSubmissions.Tests` verifies assignment-scoped repository queries using an in-memory SQLite database.

The API requires the `Instructor` role and delegates review and history queries to Application services. The services use the Domain repository contract; Infrastructure persists status updates and immutable lifecycle events with EF Core. The listing repository applies no status filter, so drafts and finalized submissions are all available to the instructor.
