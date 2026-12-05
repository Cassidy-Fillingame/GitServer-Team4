using GitServerClient.Components;
using GitServerClient.Services;

var builder = WebApplication.CreateBuilder(args);
const string AssignmentApiBaseAddressConfigurationKey = "AssignmentApi:BaseAddress";

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var assignmentApiBaseAddress = builder.Configuration.GetValue<Uri>(
    AssignmentApiBaseAddressConfigurationKey);
if (assignmentApiBaseAddress is null || !assignmentApiBaseAddress.IsAbsoluteUri)
{
    throw new InvalidOperationException(
        $"Configuration value '{AssignmentApiBaseAddressConfigurationKey}' must be an absolute URI.");
}

builder.Services.AddHttpClient<AssignmentsApiClient>(client =>
{
    client.BaseAddress = assignmentApiBaseAddress;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public partial class Program
{
}
