# Assignment Submissions

A .NET 10 Minimal API and standalone Blazor WebAssembly UI for instructors to review assignment submissions.

## Getting Started

Requirements: .NET 10 SDK and SQL Server (LocalDB works on Windows).

1. Configure the `ConnectionStrings:Assignments` connection string. A development LocalDB value is included in `AssignmentSubmissions.Api/appsettings.Development.json`; override it with user secrets or environment variables for your environment.
2. Configure `Authentication:Authority` and `Authentication:Audience` in the API to match your JWT issuer. Access tokens must contain the `Instructor` role.
3. Configure `OIDC` (`Authority`, `ClientId`, `ResponseType`, and `ApiScope`) and `ApiUrl` in `AssignmentSubmissions.Web/wwwroot/appsettings.json`. Replace example values with your identity provider's values; the provider must issue the `Instructor` role claim, and the access token audience must match the API audience. Configure the API CORS origin to match the UI origin.
4. Apply the EF Core migration:

   ```powershell
   dotnet tool install --global dotnet-ef --version 10.0.15
   dotnet ef database update --project AssignmentSubmissions.Infrastructure --startup-project AssignmentSubmissions.Api
   ```

5. Run the API:

   ```powershell
   dotnet run --project AssignmentSubmissions.Api
   ```

6. Run the UI in another terminal:

   ```powershell
   dotnet run --project AssignmentSubmissions.Web
   ```

7. Run tests:

   ```powershell
   dotnet test AssignmentSubmissions.slnx
   ```

The instructor UI offers an assignment selector, searchable submissions table, Review and History actions, a confirmation after reviews, and dialogs for viewing submission content and chronological history. Submission dates use the browser's local time; draft records without a submitted date show “Not submitted.” Use the VS Code REST Client requests in `AssignmentSubmissions.Api/Submissions.http` to call the API directly with a valid instructor token.
