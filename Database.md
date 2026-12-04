# Database

The API uses PostgreSQL via the Npgsql Entity Framework Core provider. Configure the connection as `ConnectionStrings:Assignments`; provide credentials through .NET user secrets for local development or environment variables in deployment, and do not commit real credentials.

The root `compose.yaml` can start a localhost-only PostgreSQL 17 development database. It stores data in a named Docker volume; use `docker compose down -v` only when intentionally deleting that local database.

The schema consists of:

- `Assignments` keyed by `AssignmentId`, with a required title limited to 200 characters.
- `Students` keyed by `StudentId`, with a required display name limited to 200 characters.
- `Submissions` keyed by `SubmissionId`, linked to an assignment and student. Content is limited to 20,000 characters, status is stored as a string, and assignment/student foreign keys are indexed.
- `SubmissionHistoryEvents` keyed by `SubmissionHistoryEventId`, linked to a submission. Event type is stored as a string, timestamps are UTC, descriptions are limited to 1,000 characters, and `(SubmissionId, TimestampUtc)` is indexed for chronological retrieval.

The `Reviewed` submission status is stored in the existing string status column. The PostgreSQL initial migration creates the schema, including submission history; it does not migrate existing data from a SQL Server database.

The assignment-to-submission relationship cascades on assignment deletion. Student deletion is restricted while submissions reference the student.

Generate and apply schema migrations using the EF Core tools described in `README.md`. The migrations target PostgreSQL and are not compatible with SQL Server.
