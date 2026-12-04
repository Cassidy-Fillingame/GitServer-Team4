using GitServerApplication;
using GitServerInfrastructure;
using GitServerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;
using GitServerApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IRepositoryStore, RepositoryStore>();
builder.Services.AddScoped<AssignmentAcceptanceService>();
builder.Services.AddScoped<ISubmissionStore, SubmissionStore>();
builder.Services.AddScoped<SubmissionService>();

builder.Services.AddDbContext<GitServerDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("GitServer")));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
app.MapPost("/assignments/submit", async (
    SubmitAssignmentRequest request,
    SubmissionService service) =>
{
    try
    {
        var submission = await service.SubmitAsync(
            request.StudentId,
            request.AssignmentId,
            request.RepositoryUrl,
            request.DueDate);

        return Results.Ok(new
        {
            message = "Assignment submitted successfully.",
            submission.Id,
            submission.RepositoryUrl,
            submission.SubmittedAt,
            submission.IsLate
        });
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            message = exception.Message
        });
    }
});app.MapGet("/assignments/{assignmentId}/submissions/{studentId}", async (
    int assignmentId,
    int studentId,
    SubmissionService service) =>
{
    var submissions = await service.GetSubmissionHistoryAsync(
        studentId,
        assignmentId);

    return Results.Ok(new
    {
        StudentId = studentId,
        AssignmentId = assignmentId,
        Submissions = submissions,
        MostRecentSubmission = submissions
            .OrderByDescending(submission => submission.SubmittedAt)
            .FirstOrDefault()
    });
});

app.MapPost("/assignments/accept", async (
    AcceptAssignmentRequest request,
    AssignmentAcceptanceService service) =>
{
    bool accepted = await service.AcceptAssignmentAsync(
        request.StudentId,
        request.AssignmentId);

    if (!accepted)
    {
        return Results.Conflict(new
        {
            message = "You have already accepted this assignment."
        });
    }

    return Results.Ok(new
    {
        message = "Assignment accepted successfully."
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
