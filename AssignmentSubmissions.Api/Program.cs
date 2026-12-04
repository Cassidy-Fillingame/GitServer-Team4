using AssignmentSubmissions.Api.Endpoints;
using AssignmentSubmissions.Application.Services;
using AssignmentSubmissions.Domain.Repositories;
using AssignmentSubmissions.Infrastructure.Persistence;
using AssignmentSubmissions.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Assignments");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Configure the 'Assignments' connection string before starting the API.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Authentication:Authority"];
        options.Audience = builder.Configuration["Authentication:Audience"];
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.TokenValidationParameters.RoleClaimType = "role";
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("InstructorOnly", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Instructor");
    });
});

builder.Services.AddDbContext<AssignmentsDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ISubmissionRepository, SubmissionRepository>();
builder.Services.AddScoped<ISubmissionReviewService, SubmissionReviewService>();
builder.Services.AddScoped<ISubmissionHistoryService, SubmissionHistoryService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorWeb", policy =>
        policy.WithOrigins(
                builder.Configuration["WebClient:Origin"] ?? "https://localhost:5002")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("BlazorWeb");
app.UseAuthentication();
app.UseAuthorization();
app.MapSubmissionEndpoints();

app.Run();

/// <summary>
/// Entry point type exposed for API hosting and integration tests.
/// </summary>
public partial class Program
{
}
